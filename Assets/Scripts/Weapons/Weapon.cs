using System;
using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    [Header("Weapon Data")]
    [SerializeField] private WeaponData weaponData;

    private float fireTimer;

    [Header("References")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private LayerMask hitLayers;


    [Header("Ammo Settings")]
    
    [SerializeField] private int reserveAmmo = 120;

    private int currentAmmo;
    private bool isReloading;

    public event Action<int, int> OnAmmoChanged;
    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;


    void Awake()
    {
        currentAmmo = weaponData.magazineSize;
        reserveAmmo = weaponData.startingReserveAmmo;
    }


    void Update()
    {
        HandleReload();
        HandleFire();
    }

    void HandleFire()
    {
        float fireInterval = 1f / weaponData.fireRate;

        fireTimer -= Time.deltaTime;

        if (Input.GetMouseButton(0) &&
            fireTimer <= 0f &&
            !isReloading &&
            currentAmmo > 0)
        {
            Shoot();
            fireTimer = fireInterval;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isReloading = false;
    }

    void Shoot()
    {
        currentAmmo -= 1;
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
        Debug.Log("Ammo: " + currentAmmo);
        Vector3 targetPoint = playerCamera.position
                            + playerCamera.forward * weaponData.range;

        if (Physics.Raycast(playerCamera.position,
                            playerCamera.forward,
                            out RaycastHit hit,
                            weaponData.range,
                            hitLayers))
        {

            if(hit.collider.TryGetComponent<Health>(out Health health))
                health.TakeDamage(weaponData.damage);

            targetPoint = hit.point;
        }

        Debug.DrawLine(muzzlePoint.position,
                       targetPoint,
                       Color.red,
                       0.2f);
    }

    void HandleReload()
    {
        if (isReloading)
            return;

        if (currentAmmo >= weaponData.magazineSize || reserveAmmo <= 0)
            return;

        if (Input.GetKeyDown(KeyCode.R) || currentAmmo <= 0)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;

        Debug.Log("Reload başladı");

        yield return new WaitForSeconds(weaponData.reloadDuration);

        int missingAmmo = weaponData.magazineSize - currentAmmo;
        int ammoToReload = Mathf.Min(missingAmmo, reserveAmmo);

        currentAmmo += ammoToReload;
        reserveAmmo -= ammoToReload;

        isReloading = false;

        Debug.Log("Reload bitti");
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
        Debug.Log("Mühimmat: " + currentAmmo + "/" + reserveAmmo);
    }
}
