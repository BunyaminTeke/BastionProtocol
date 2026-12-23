using UnityEngine;

public class CastleEntrance : MonoBehaviour, IInteractable
{
    [SerializeField] private CharacterController playerController;
    [SerializeField] private Transform returnPoint;

    public string InteractionText => "Return to Base";
    public bool CanInteract => true;

    public void Interact()
    {
        playerController.enabled = false;

        playerController.transform.position = returnPoint.position;

        playerController.enabled = true;
    }
}