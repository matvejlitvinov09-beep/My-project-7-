using UnityEngine;

public class AmbientManager : MonoBehaviour
{
    public AudioSource forestAmbient;
    public AudioSource caveAmbient;
    public float crossfadeDuration = 2.0f;

    private bool isFading = false;
    private float elapsed = 0f;
    private AudioSource currentOut;
    private AudioSource currentIn;
    private float startVolumeOut;

    public void TransitionToCave()
    {
        StartTransition(forestAmbient, caveAmbient);
    }

    public void TransitionToForest()
    {
        StartTransition(caveAmbient, forestAmbient);
    }

    private void StartTransition(AudioSource fadeOut, AudioSource fadeIn)
    {
        currentOut = fadeOut;
        currentIn = fadeIn;
        startVolumeOut = currentOut.volume;

        currentIn.volume = 0f;
        currentIn.Play();

        elapsed = 0f;
        isFading = true;
    }

    private void Update()
    {
        if (!isFading) return;

        elapsed += Time.deltaTime;
        float t = elapsed / crossfadeDuration;

        currentOut.volume = Mathf.Lerp(startVolumeOut, 0f, t);
        currentIn.volume = Mathf.Lerp(0f, 0.5f, t);

        if (elapsed >= crossfadeDuration)
        {
            currentOut.Stop();
            currentOut.volume = startVolumeOut;
            currentIn.volume = 0.5f;
            isFading = false;
        }
    }
}