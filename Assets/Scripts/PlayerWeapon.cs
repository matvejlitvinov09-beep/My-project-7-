using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    public WeaponData[] availableWeapons;
    public WeaponData currentWeapon;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) EquipWeapon(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) EquipWeapon(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) EquipWeapon(2);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && currentWeapon != null)
        {
            Debug.Log($"Стріляємо з {currentWeapon.weaponName}! Урон: {currentWeapon.damage}");
        }
    }

    void EquipWeapon(int index)
    {
        if (index < availableWeapons.Length)
        {
            currentWeapon = availableWeapons[index];
            Debug.Log($"Екіпіровано: {currentWeapon.weaponName}");
        }
    }
}