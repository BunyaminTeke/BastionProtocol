using System;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private LayerMask interactionLayers;

    private IInteractable currentInteractable;

    public event Action<string, bool> OnInteractionChanged;

    private string lastMessage = string.Empty;
    private bool lastCanInteract;

    void Update()
    {
        DetectInteractable();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentInteractable != null &&
                currentInteractable.CanInteract)
            {
                currentInteractable.Interact();
            }
        }
    }

    void DetectInteractable()
    {
        currentInteractable = null;

        if (Physics.Raycast(
            playerCamera.position,
            playerCamera.forward,
            out RaycastHit hit,
            interactionRange,
            interactionLayers))
        {
            currentInteractable =
                hit.collider.GetComponentInParent<IInteractable>();
        }

        if (currentInteractable != null)
        {
            NotifyInteractionChanged(
                currentInteractable.InteractionText,
                currentInteractable.CanInteract
            );
        }
        else
        {
            NotifyInteractionChanged(string.Empty, false);
        }
    }

    void NotifyInteractionChanged(string message, bool canInteract)
    {
        if (lastMessage == message &&
            lastCanInteract == canInteract)
        {
            return;
        }

        lastMessage = message;
        lastCanInteract = canInteract;

        OnInteractionChanged?.Invoke(message, canInteract);
    }

    void OnDisable()
    {
        currentInteractable = null;

        NotifyInteractionChanged(string.Empty, false);
    }
}