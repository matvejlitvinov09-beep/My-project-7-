using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastBasic : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("Під курсором: " + hit.transform.name);
            Debug.Log("Відстань: " + hit.distance.ToString("F2") + "м");
        }
    }
}