using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastLayers : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        LayerMask mask = LayerMask.GetMask("Clickable");

        if (Physics.Raycast(ray, out hit, 100f, mask))
        {
            // Малюємо промінь і нормаль у вікні Scene View
            Debug.DrawLine(ray.origin, hit.point, Color.green);
            Debug.DrawRay(hit.point, hit.normal * 2f, Color.blue);

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Renderer rend = hit.transform.GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material.color = Color.green;
                }
                Debug.Log("Клік по Clickable: " + hit.transform.name);
            }
        }
    }
}