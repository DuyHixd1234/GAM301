using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioMixer mixer;

    public void SetMusicVolume(float value)
    {
        float dB = Mathf.Lerp(-80f, 0f, value);
        mixer.SetFloat("Music Volume", dB);
    }

    public void SetSFXVolume(float value)
    {
        float dB = Mathf.Lerp(-80f, 0f, value);
        mixer.SetFloat("SFX Volume", dB);
    }
}
