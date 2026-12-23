using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    private bool isCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.TryGetComponent<WeaponController>(
            out WeaponController weaponController))
        {
            isCollected = true;

            weaponController.RefillAmmo();

            Destroy(gameObject);
        }
    }
}