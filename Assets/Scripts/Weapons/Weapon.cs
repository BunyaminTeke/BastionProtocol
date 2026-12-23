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
    [SerializeField] private float minDamageMultiplier = 0.8f;
    [SerializeField] private float maxDamageMultiplier = 2f;

    private int currentAmmo;
    private bool isReloading;

    public event Action<int, int> OnAmmoChanged;
    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;

    [SerializeField] private AudioSource weaponAudio;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private BulletTracer bulletTracerPrefab;
    [SerializeField] private CameraRecoil cameraRecoil;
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

    void SpawnBulletTracer(Vector3 targetPoint)
    {
        if (bulletTracerPrefab == null) return;

        BulletTracer tracer = Instantiate(bulletTracerPrefab);

        tracer.Initialize(
            muzzlePoint.position,
            targetPoint
        );
    }

    void OnDisable()
    {
        StopAllCoroutines();
        isReloading = false;

        if (weaponAudio != null)
        {
            weaponAudio.Stop();
        }
    }
    void Shoot()
    {
        if (weaponData.fireSound != null)
        {
            weaponAudio.PlayOneShot(weaponData.fireSound);
        }
        
        if (muzzleFlash != null)
        {
            muzzleFlash.Emit(12);
        }

        currentAmmo -= 1;
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);

        Vector3 targetPoint = playerCamera.position
                            + playerCamera.forward * weaponData.range;

        if (Physics.Raycast(playerCamera.position,
                            playerCamera.forward,
                            out RaycastHit hit,
                            weaponData.range,
                            hitLayers))
        {

            if(hit.collider.TryGetComponent<Health>(out Health health))
                health.TakeDamage(CalculateDamage(hit));

            targetPoint = hit.point;
        }

        SpawnBulletTracer(targetPoint);

        cameraRecoil.AddRecoil(
            weaponData.verticalRecoil,
            weaponData.horizontalRecoil
        );

    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0) return;

        reserveAmmo += amount;

        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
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

        if (weaponData.reloadSound != null)
        {
            weaponAudio.PlayOneShot(weaponData.reloadSound);
        }

        yield return new WaitForSeconds(weaponData.reloadDuration);

        int missingAmmo = weaponData.magazineSize - currentAmmo;
        int ammoToReload = Mathf.Min(missingAmmo, reserveAmmo);

        currentAmmo += ammoToReload;
        reserveAmmo -= ammoToReload;

        isReloading = false;
    
        OnAmmoChanged?.Invoke(currentAmmo, reserveAmmo);
  
    }
    private float CalculateDamage(RaycastHit hit)
    {
        Bounds bounds = hit.collider.bounds;

        float hitHeight = Mathf.InverseLerp(
            bounds.min.y,
            bounds.max.y,
            hit.point.y
        );

        float damageMultiplier = Mathf.Lerp(
            minDamageMultiplier,
            maxDamageMultiplier,
            hitHeight
        );

        return weaponData.damage * damageMultiplier;
    }
}
