using System;
using UnityEngine;

public class GrenadeController : MonoBehaviour
{
    [SerializeField] private GameObject grenadePrefab;
    [SerializeField] private Transform grenadeSpawnPoint;
    [SerializeField] private float throwForce = 15f;
    [SerializeField] private int maxGrenadeCount = 3;

    private int currentGrenadeCount;

    public event Action<int, int> OnGrenadeCountChanged;

    public int CurrentGrenadeCount => currentGrenadeCount;
    public int MaxGrenadeCount => maxGrenadeCount;


    private void Awake()
    {
        currentGrenadeCount = maxGrenadeCount;
    }

    private void Update()
    {

        if(Input.GetKeyDown(KeyCode.G))
        {
            ThrowGrenade();
        }

    }

    private void ThrowGrenade()
    {
        if (currentGrenadeCount <= 0)
            return;

        GameObject grenade = Instantiate(grenadePrefab, grenadeSpawnPoint.position, grenadeSpawnPoint.rotation);

        if(grenade.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(grenadeSpawnPoint.forward * throwForce, ForceMode.Impulse);
            currentGrenadeCount--;
            OnGrenadeCountChanged?.Invoke(currentGrenadeCount, maxGrenadeCount);
            Debug.Log("Kalan Bomba Sayısı: " + currentGrenadeCount);
        }
        else
        {
            Debug.LogError("Grenade Rigidbody bulunamadı!");
            Destroy(grenade);
        }
    }

    public bool AddGrenade(int amount)
    {
        if (amount <= 0) return false;

        if (currentGrenadeCount >= maxGrenadeCount)
            return false;

        currentGrenadeCount = Mathf.Min(
            currentGrenadeCount + amount,
            maxGrenadeCount
        );

        OnGrenadeCountChanged?.Invoke(
            currentGrenadeCount,
            maxGrenadeCount
        );

        return true;
    }

}