using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{

    [SerializeField] private Transform playerCamera;
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private LayerMask interactionLayers;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            HandleInteraction();
        }
    }

    void HandleInteraction()
    {
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit , interactionRange, interactionLayers))
        {
        
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

            if(interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}
