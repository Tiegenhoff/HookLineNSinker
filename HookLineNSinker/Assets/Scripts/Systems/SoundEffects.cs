using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class SoundEffects : MonoBehaviour
{
    private const string VolumeKey = "HookLineNSinker.Audio.SoundEffectsVolume";
    private static SoundEffects instance;
    private static bool volumeLoaded;
    private static float effectsVolume;
    public static event System.Action<float> VolumeChanged;
    private AudioSource source;

    public static float Volume
    {
        get
        {
            if (!volumeLoaded)
            {
                effectsVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
                volumeLoaded = true;
            }
            return effectsVolume;
        }
    }

    public static void SetVolume(float volume)
    {
        effectsVolume = Mathf.Clamp01(volume);
        volumeLoaded = true;
        PlayerPrefs.SetFloat(VolumeKey, effectsVolume);
        if (instance != null && instance.source != null)
            instance.source.volume = effectsVolume;
        VolumeChanged?.Invoke(effectsVolume);
    }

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
        source.volume = Volume;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
