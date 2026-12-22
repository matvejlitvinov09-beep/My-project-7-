using UnityEngine;

public class ItemObject : MonoBehaviour
{
    public ItemData itemData;
    public ItemUI itemUI;

    private void OnMouseDown()
    {
        Debug.Log("Клик по предмету: " + gameObject.name);

        if (itemData == null)
        {
            Debug.LogError("Не назначен ItemData на " + gameObject.name);
            return;
        }
        if (itemUI == null)
        {
            Debug.LogError("Не назначен ItemUI на " + gameObject.name);
            return;
        }

        itemUI.ShowItem(itemData);
    }
}