using UnityEngine;

public sealed class SoundEffects : MonoBehaviour
{
    private static SoundEffects instance;
    private AudioSource source;

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
        {
            return;
        }
        if (instance == null)
        {
            GameObject soundObject = new GameObject("SoundEffects");
            DontDestroyOnLoad(soundObject);
            instance = soundObject.AddComponent<SoundEffects>();
        }
        instance.source.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
