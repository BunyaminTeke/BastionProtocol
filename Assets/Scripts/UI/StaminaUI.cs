using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class StaminaUI : MonoBehaviour
{
    [SerializeField] private PlayerMovements playerMovements;
    private Slider slider;

    private void Start()
    {
        UpdateStaminaUI(playerMovements.Stamina, playerMovements.MaxStamina);
    }

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }
    private void OnEnable()
    {
        playerMovements.OnStaminaChanged += UpdateStaminaUI;
    }

    private void OnDisable()
    {
        playerMovements.OnStaminaChanged -= UpdateStaminaUI;
    }

    void UpdateStaminaUI(float currentStamina, float maxStamina)
    {
        slider.value = currentStamina / maxStamina;
    }
}