using UnityEngine;

[CreateAssetMenu(fileName = "NewBuilding", menuName = "GameData/BuildingData")]
public class BuildingData : ScriptableObject
{
    public string buildingName = "Будівля";
    public GameObject prefab;
    public int cost = 100;
}