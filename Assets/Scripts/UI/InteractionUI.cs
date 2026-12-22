using UnityEngine;
using TMPro;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private GameObject keySymbol;
    [SerializeField] private TextMeshProUGUI actionText;

    void OnEnable()
    {
        playerInteraction.OnInteractionChanged += UpdateInteractionUI;
    }

    void OnDisable()
    {
        playerInteraction.OnInteractionChanged -= UpdateInteractionUI;
    }

    void UpdateInteractionUI(string message, bool canInteract)
    {
        if (string.IsNullOrEmpty(message))
        {
            interactionPanel.SetActive(false);
            return;
        }

        interactionPanel.SetActive(true);

        actionText.text = message;
        keySymbol.SetActive(canInteract);

        actionText.color = canInteract
            ? Color.white
            : Color.yellow;
    }
}