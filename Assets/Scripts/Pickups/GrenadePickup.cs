using UnityEngine;

public class GrenadePickup : MonoBehaviour
{
    [SerializeField] private int grenadeAmount = 1;

    private bool isCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.TryGetComponent<GrenadeController>(
            out GrenadeController grenadeController))
        {
            if (grenadeController.AddGrenade(grenadeAmount))
            {
                isCollected = true;

                Destroy(gameObject);
            }
        }
    }
}