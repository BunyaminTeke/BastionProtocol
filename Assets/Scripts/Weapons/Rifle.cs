using System.Collections;
using UnityEngine;

public class Rifle : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float fireRate = 10f;
    [SerializeField] private float range = 100f;
    private float fireTimer;

    [Header("References")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private LayerMask hitLayers;


    [Header("Ammo Settings")]
    [SerializeField] private int magazineSize = 30;
    [SerializeField] private int reserveAmmo = 120;
    [SerializeField] private float reloadDuration = 2f;

    private int currentAmmo;
    private bool isReloading;


    void Awake()
    {
        currentAmmo = magazineSize;
    }


    void Update()
    {
        HandleReload();
        HandleFire();
    }

    void HandleFire()
    {
        float fireInterval = 1f / fireRate;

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

    void Shoot()
    {
        currentAmmo -= 1;
        Vector3 targetPoint = playerCamera.position
                            + playerCamera.forward * range;

        if (Physics.Raycast(playerCamera.position,
                            playerCamera.forward,
                            out RaycastHit hit,
                            range,
                            hitLayers))
        {

            if(hit.collider.TryGetComponent<Health>(out Health health))
                health.TakeDamage(damage);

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

        if (currentAmmo >= magazineSize || reserveAmmo <= 0)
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

        yield return new WaitForSeconds(reloadDuration);

        int missingAmmo = magazineSize - currentAmmo;
        int ammoToReload = Mathf.Min(missingAmmo, reserveAmmo);

        currentAmmo += ammoToReload;
        reserveAmmo -= ammoToReload;

        isReloading = false;

        Debug.Log("Reload bitti");
        Debug.Log("Mühimmat: " + currentAmmo + "/" + reserveAmmo);
    }
}
