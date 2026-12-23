using UnityEngine;

public class DamageTextSpawner : MonoBehaviour
{
    [SerializeField] private DamageText damageTextPrefab;
    [SerializeField] private float heightOffset = 2f;
    [SerializeField] private float randomOffset = 0.3f;

    private void OnEnable()
    {
        Health.OnAnyDamageTaken += HandleDamageTaken;
    }

    private void OnDisable()
    {
        Health.OnAnyDamageTaken -= HandleDamageTaken;
    }

    private void HandleDamageTaken(
        Health damagedHealth,
        float damage,
        bool isKill)
    {
        if (!damagedHealth.TryGetComponent<EnemyMovement>(out _))
            return;

        Vector3 spawnPosition = damagedHealth.transform.position;

        spawnPosition += Vector3.up * heightOffset;

        spawnPosition += new Vector3(
            Random.Range(-randomOffset, randomOffset),
            0f,
            Random.Range(-randomOffset, randomOffset)
        );

        DamageText damageText = Instantiate(
            damageTextPrefab,
            spawnPosition,
            Quaternion.identity
        );

        damageText.Initialize(damage, isKill);
    }
}