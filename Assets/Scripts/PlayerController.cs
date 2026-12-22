using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody _rigidbody;

    [SerializeField] private float _walkSpeed = 2f;
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _smoothForce = 8f;

    private const string XAXIS = "Horizontal";
    private const string YAXIS = "Vertical";

    private Vector3 _currentDirection;
    private Vector3 _targetDirection;
    private bool _isRunning;

    private void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        // Считывание клавиш через новую Input System
        if (Keyboard.current != null)
        {
            // Влево / вправо (A / D или стрелки)
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;

            // Вперед / назад (W / S или стрелки)
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical -= 1f;

            // Бег на левый Shift
            _isRunning = Keyboard.current.leftShiftKey.isPressed;
        }

        // Сохраняем вектор направления
        _currentDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // Вызываем обновление анимаций
        DoAnim();
    }

    private void FixedUpdate()
    {
        // 2. ФІЗИКА (Завжди в FixedUpdate)
        DoMove();
    }

    private void SmoothDirection()
    {
        // Згладжуємо напрямок руху
        _currentDirection = Vector3.Lerp(_currentDirection, _targetDirection, Time.deltaTime * _smoothForce);
    }

    private void DoMove()
    {
        float currentSpeed = _isRunning ? _runSpeed : _walkSpeed;

        // Якщо напрямок по Z від'ємний (рух назад), зменшуємо швидкість удвічі
        if (_currentDirection.z < 0)
        {
            currentSpeed *= 0.5f;
        }

        // Задаємо швидкість напряму. Це прибирає ефект "ковзання на льоду"
        Vector3 targetVelocity = _currentDirection * currentSpeed;

        _rigidbody.linearVelocity = targetVelocity;
    }

    private void DoAnim()
    {
        // Зазвичай Z - це рух вперед/назад (Speed), а X - вліво/вправо (Strafe)
        // Додав множник для анімації бігу, якщо це підтримується твоїм Blend Tree
        float animSpeedMultiplier = _isRunning ? 2f : 1f;

        animator.SetFloat("Speed", _currentDirection.x);
        animator.SetFloat("Strafe", _currentDirection.z * animSpeedMultiplier);

    }
}
