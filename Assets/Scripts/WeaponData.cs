using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "GameData/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public int damage;
    public float fireRate;
}