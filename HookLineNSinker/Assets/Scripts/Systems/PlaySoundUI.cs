using UnityEngine;

public class PlaySoundUI : MonoBehaviour
{
    public void PlaySound(AudioClip sound)
    {
        SoundEffects.Play(sound);
    }
}
