using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData",
                 menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Audio Settings")]
    public AudioClip fireSound;
    public AudioClip reloadSound;

    public string weaponName;

    public float damage = 25f;
    public float fireRate = 10f;
    public float range = 100f;

    public int magazineSize = 30;
    public int startingReserveAmmo = 120;
    public float reloadDuration = 2f;

    public float verticalRecoil = 1f;
    public float horizontalRecoil = 0.3f;
}