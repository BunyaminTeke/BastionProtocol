using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class AmmoUI : MonoBehaviour
{
    [SerializeField] private WeaponController weaponController;

    private TextMeshProUGUI ammoText;
    private Weapon currentWeapon;

    private void Awake()
    {
        ammoText = GetComponent<TextMeshProUGUI>();
    }
    private void Start()
    {
        HandleWeaponChanged(weaponController.CurrentWeapon);
    }

    private void OnEnable()
    {
        weaponController.OnWeaponChanged += HandleWeaponChanged;
    }

    private void OnDisable()
    {
        weaponController.OnWeaponChanged -= HandleWeaponChanged;

        if (currentWeapon != null)
        {
            currentWeapon.OnAmmoChanged -= UpdateAmmoUI;
        }

    }

    void HandleWeaponChanged(Weapon newWeapon)
    {
        if (currentWeapon != null)
        {
            currentWeapon.OnAmmoChanged -= UpdateAmmoUI;
        }

        currentWeapon = newWeapon;
        currentWeapon.OnAmmoChanged += UpdateAmmoUI;

        UpdateAmmoUI(currentWeapon.CurrentAmmo,
             currentWeapon.ReserveAmmo);
    }

    void UpdateAmmoUI(int currentAmmo, int reserveAmmo)
    {
        ammoText.text = $"{currentAmmo} / {reserveAmmo}";
    }
}