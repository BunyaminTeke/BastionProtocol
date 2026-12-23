using UnityEngine;

public class SupplySpawner : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;

    [SerializeField] private GameObject ammoPickupPrefab;
    [SerializeField] private GameObject grenadePickupPrefab;

    [SerializeField] private Transform ammoSpawnPoint;
    [SerializeField] private Transform grenadeSpawnPoint;

    private GameObject currentAmmoPickup;
    private GameObject currentGrenadePickup;

    private void OnEnable()
    {
        enemySpawner.OnWaveCompleted += SpawnSupplies;
    }

    private void OnDisable()
    {
        enemySpawner.OnWaveCompleted -= SpawnSupplies;
    }

    private void SpawnSupplies()
    {
        if (currentAmmoPickup == null)
        {
            currentAmmoPickup = Instantiate(
                ammoPickupPrefab,
                ammoSpawnPoint.position,
                ammoSpawnPoint.rotation
            );
        }

        if (currentGrenadePickup == null)
        {
            currentGrenadePickup = Instantiate(
                grenadePickupPrefab,
                grenadeSpawnPoint.position,
                grenadeSpawnPoint.rotation
            );
        }
    }
}