using UnityEngine;
using UnityEngine.InputSystem;

public class NormalVisualizer : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // Зелений промінь від камери до точки зіткнення
            Debug.DrawLine(ray.origin, hit.point, Color.green);
            // Синій вектор нормалі (збільшив у 2 рази, щоб краще було видно)
            Debug.DrawRay(hit.point, hit.normal * 2f, Color.blue);

            Debug.Log($"{hit.transform.name} | Normal: {hit.normal}");
        }
    }
}