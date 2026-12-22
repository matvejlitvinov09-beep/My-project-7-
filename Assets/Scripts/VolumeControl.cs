using UnityEngine;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    public Slider volumeSlider;
    private AudioSource audioSource;
    private const string VOLUME_KEY = "MasterVolume";

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 1.0f);
        volumeSlider.value = savedVolume;
        audioSource.volume = savedVolume;
    }

    public void ChangeVolume()
    {
        float newVolume = volumeSlider.value;
        audioSource.volume = newVolume;
        PlayerPrefs.SetFloat(VOLUME_KEY, newVolume);
        PlayerPrefs.Save();
    }

    public void ResetVolume()
    {
        float defaultVolume = 1.0f;
        volumeSlider.value = defaultVolume;
        audioSource.volume = defaultVolume;
        PlayerPrefs.SetFloat(VOLUME_KEY, defaultVolume);
        PlayerPrefs.Save();
    }
}