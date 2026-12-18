using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData",
                 menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;

    public float damage = 25f;
    public float fireRate = 10f;
    public float range = 100f;

    public int magazineSize = 30;
    public int startingReserveAmmo = 120;
    public float reloadDuration = 2f;
}