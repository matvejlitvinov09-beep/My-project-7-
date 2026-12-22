using UnityEngine;
using UnityEngine.InputSystem;

public class CampfireController : MonoBehaviour
{
    public ParticleSystem flame;
    public ParticleSystem smoke;
    public ParticleSystem sparks;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Ignite();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            Extinguish();
        }
    }

    public void Ignite()
    {
        if (flame != null) flame.Play();
        if (smoke != null) smoke.Play();
        if (sparks != null) sparks.Play();
    }

    public void Extinguish()
    {
        if (flame != null) flame.Stop();
        if (smoke != null) smoke.Stop();
        if (sparks != null) sparks.Stop();
    }
}