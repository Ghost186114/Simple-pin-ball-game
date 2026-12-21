using UnityEngine;
using UnityEngine.Audio;

public static class VolumeSettings
{
    // Exposed parameter names in the AudioMixer. These must match the names in the mixer exactly.
    public const string MusicParam = "MusicVolume";
    public const string SfxParam = "SFXVolume";

    private const float DefaultVolume = 1f;

    // Minimum volume value to avoid logarithm of zero. This is a small positive number close to zero.
    private const float MinVolume = 0.0001f;

    // Loads a saved volume value from PlayerPrefs. If no value has been saved yet, it returns the default volume.
    public static float Load(string param)
    {
        return PlayerPrefs.GetFloat(param, DefaultVolume);
    }

    // Saves a volume value to PlayerPrefs and applies it to the AudioMixer. The value is clamped between MinVolume and 1. It converts the linear volume to decibels for the mixer.
    public static void Set(AudioMixer mixer, string param, float value)
    {
        value = Mathf.Clamp(value, MinVolume, 1f);

        // Convert linear volume to decibels. The formula for converting linear gain to decibels is 20 * log10(linearGain). This is necessary because the AudioMixer expects volume in decibels.
        float decibels = Mathf.Log10(value) * 20f;

        // Set the volume in the mixer.
        if (!mixer.SetFloat(param, decibels))
        {
            Debug.LogWarning($"MainMixer has no exposed parameter called '{param}'. Check the spelling.");
        }

        PlayerPrefs.SetFloat(param, value);
    }

    // Applies the saved volume settings to the provided AudioMixer. It retrieves the saved values for music and SFX volumes and sets them in the mixer.
    public static void ApplySaved(AudioMixer mixer)
    {
        Set(mixer, MusicParam, Load(MusicParam));
        Set(mixer, SfxParam, Load(SfxParam));
    }
}