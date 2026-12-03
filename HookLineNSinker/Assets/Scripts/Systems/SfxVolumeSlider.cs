using UnityEngine;
using UnityEngine.UI;

// Attach to a UI Slider that controls SoundEffects.Play.
[RequireComponent(typeof(Slider))]
public sealed class SfxVolumeSlider : MonoBehaviour
{
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        if (slider == null) slider = GetComponent<Slider>();
        SoundEffects.VolumeChanged += Refresh;
        slider.onValueChanged.AddListener(OnSliderChanged);
        Refresh(SoundEffects.Volume);
    }

    private void OnDisable()
    {
        SoundEffects.VolumeChanged -= Refresh;
        if (slider != null) slider.onValueChanged.RemoveListener(OnSliderChanged);
        PlayerPrefs.Save();
    }

    private void OnSliderChanged(float ignored)
    {
        SoundEffects.SetVolume(slider.normalizedValue);
    }

    private void Refresh(float value)
    {
        slider.SetValueWithoutNotify(Mathf.Lerp(slider.minValue, slider.maxValue, value));
    }
}
