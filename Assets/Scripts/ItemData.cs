using UnityEngine;

public enum ItemType { Weapon, Armor, Potion, Key }

[CreateAssetMenu(fileName = "NewItem", menuName = "GameData/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string description;
    public Sprite icon;
    public ItemType itemType;
    public int value;
    public bool isStackable;
}