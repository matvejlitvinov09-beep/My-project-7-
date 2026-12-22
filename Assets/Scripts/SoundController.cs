using UnityEngine;
using UnityEngine.InputSystem;

public class SoundController : MonoBehaviour
{
    public AudioSource audioSource;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            audioSource.Play();
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            audioSource.Pause();
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            audioSource.Stop();
        }
    }
}