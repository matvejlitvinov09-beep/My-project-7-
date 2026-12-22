using UnityEngine;
using UnityEngine.InputSystem;

public class AnimSwitcher : MonoBehaviour
{
    private Animator anim;
    private float targetSpeed = 0f; // Какую скорость мы хотим получить
    public float smoothSpeed = 3f;  // Скорость плавности (чем больше, тем быстрее разгоняется)

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            // Задаем целевую скорость по клавишам
            if (keyboard.digit0Key.wasPressedThisFrame || keyboard.numpad0Key.wasPressedThisFrame)
            {
                targetSpeed = 0f;
            }
            if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
            {
                targetSpeed = 0.5f;
            }
            if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
            {
                targetSpeed = 1f;
            }
        }

        // Плавно подтягиваем текущее значение Blend к targetSpeed
        float currentBlend = anim.GetFloat("Blend");
        float newBlend = Mathf.MoveTowards(currentBlend, targetSpeed, smoothSpeed * Time.deltaTime);

        anim.SetFloat("Blend", newBlend);
    }
}