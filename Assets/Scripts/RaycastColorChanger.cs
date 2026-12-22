using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastColorChanger : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Renderer rend = hit.transform.GetComponent<Renderer>();

                if (rend != null)
                {
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        rend.material.color = Color.green;
                    }
                    else if (Mouse.current.rightButton.wasPressedThisFrame)
                    {
                        rend.material.color = Color.red;
                    }
                }
            }
        }
    }
}