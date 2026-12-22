using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemUI : MonoBehaviour
{
    public GameObject infoPanel;
    public Image iconImage;
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public TMP_Text statsText;

    private ItemData currentItem;

    private void Start()
    {
        infoPanel.SetActive(false); // прячем панель при старте
    }

    public void ShowItem(ItemData data)
    {
        currentItem = data;
        infoPanel.SetActive(true);
        nameText.text = data.itemName;
        descriptionText.text = data.description;
        statsText.text = $"Тип: {data.itemType} | Ціна: {data.value} | Складається в стопку: {(data.isStackable ? "Так" : "Ні")}";

        if (data.icon != null)
        {
            iconImage.sprite = data.icon;
            iconImage.enabled = true;
        }
        else
        {
            iconImage.enabled = false;
        }
    }

    public void ClearSelection()
    {
        currentItem = null;
        infoPanel.SetActive(false);
    }
}