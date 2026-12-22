using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class AdvancedSpawner : MonoBehaviour
{
    [Header("Дані будівлі")]
    public BuildingData buildingData;
    public GameObject prefabToSpawn; // запасной вариант, если buildingData не назначен

    [Header("Ресурси")]
    public int resources = 1500;
    public TMP_Text resourcesText;

    [Header("Обмеження")]
    public int maxObjects = 15;
    public float minDistanceBetween = 2f;
    public LayerMask spawnableLayers;

    [Header("Попередній перегляд (необов'язково)")]
    public GameObject previewObject;

    private int spawnedCount = 0;
    private List<GameObject> spawnedObjects = new List<GameObject>();
    private List<Vector3> spawnedPositions = new List<Vector3>();

    void Start()
    {
        UpdateResourcesUI();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        HandlePreview();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TrySpawn();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TryRemove();
        }
    }

    void HandlePreview()
    {
        if (previewObject == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, spawnableLayers))
        {
            previewObject.SetActive(true);
            previewObject.transform.position = hit.point + hit.normal * 0.1f;
            previewObject.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
        }
        else
        {
            previewObject.SetActive(false);
        }
    }

    void TrySpawn()
    {
        if (spawnedCount >= maxObjects)
        {
            Debug.Log("Досягнуто максимум об'єктів: " + maxObjects);
            return;
        }

        int cost = buildingData != null ? buildingData.cost : 0;
        if (resources < cost)
        {
            Debug.Log("Недостатньо ресурсів");
            return;
        }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, spawnableLayers))
        {
            if (IsTooClose(hit.point))
            {
                Debug.Log("Занадто близько до іншого об'єкта!");
                return;
            }

            GameObject prefab = (buildingData != null && buildingData.prefab != null) ? buildingData.prefab : prefabToSpawn;
            Vector3 pos = hit.point + hit.normal * 0.1f;
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal);

            GameObject spawned = Instantiate(prefab, pos, rot);
            spawnedObjects.Add(spawned);
            spawnedPositions.Add(hit.point);
            spawnedCount++;

            resources -= cost;
            UpdateResourcesUI();

            Debug.Log($"Заспавнено {spawnedCount}/{maxObjects}. Залишилось монет: {resources}");
        }
    }

    void TryRemove()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            GameObject hitObj = hit.collider.gameObject;
            int index = spawnedObjects.IndexOf(hitObj);

            if (index == -1)
            {
                hitObj = hit.collider.transform.root.gameObject;
                index = spawnedObjects.IndexOf(hitObj);
            }

            if (index != -1)
            {
                int refund = buildingData != null ? buildingData.cost : 0;
                resources += refund;
                UpdateResourcesUI();

                Destroy(spawnedObjects[index]);
                spawnedObjects.RemoveAt(index);
                spawnedPositions.RemoveAt(index);
                spawnedCount--;

                Debug.Log($"Будівлю видалено (+{refund} монет). Залишилось об'єктів: {spawnedCount}/{maxObjects}");
            }
        }
    }

    void UpdateResourcesUI()
    {
        if (resourcesText != null)
        {
            resourcesText.text = $"Ресурси: {resources}";
        }
    }

    bool IsTooClose(Vector3 newPosition)
    {
        foreach (Vector3 existingPos in spawnedPositions)
        {
            if (Vector3.Distance(newPosition, existingPos) < minDistanceBetween)
                return true;
        }
        return false;
    }
}