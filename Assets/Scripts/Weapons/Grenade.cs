using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    [SerializeField] private float explosionDelay = 3f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionDamage = 150f;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private LayerMask enemyLayer;


    private void Start()
    {
        StartCoroutine(ExplosionRoutine());
    }

    private IEnumerator ExplosionRoutine()
    {
        yield return new WaitForSeconds(explosionDelay);

        Explode();

    }

    private void Explode()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius, enemyLayer);

        HashSet<Health> damagedEnemies = new HashSet<Health>();
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        
        Destroy(explosion, 4f);

        foreach (var item in hitColliders)
        {
            if(item.TryGetComponent<Health>(out Health targetHealth))
            {
                if (damagedEnemies.Add(targetHealth))
                    targetHealth.TakeDamage(explosionDamage);
                
            }
        }
        Destroy(gameObject);

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}