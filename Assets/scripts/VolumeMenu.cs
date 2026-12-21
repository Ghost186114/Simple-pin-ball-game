using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class VolumeMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    // Start is called before the first frame update
    private void Start()
    {
        // Load the saved volume settings and apply them to the sliders and audio mixer.
        musicSlider.SetValueWithoutNotify(VolumeSettings.Load(VolumeSettings.MusicParam));
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Load(VolumeSettings.SfxParam));

        VolumeSettings.ApplySaved(mixer);

        // Add listeners to the sliders to update the volume settings when they are changed.
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    private void SetMusicVolume(float value)
    {
        VolumeSettings.Set(mixer, VolumeSettings.MusicParam, value);
    }

    private void SetSfxVolume(float value)
    {
        VolumeSettings.Set(mixer, VolumeSettings.SfxParam, value);
    }

    // Ensure that the volume settings are saved when the application is closed or the object is destroyed.
    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}