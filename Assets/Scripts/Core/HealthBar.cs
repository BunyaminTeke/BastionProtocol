using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        UpdateHealthBar(health.CurrentHealth, health.MaxHealth);
    }

    private void OnEnable()
    {
        health.OnHealthChanged += UpdateHealthBar;
    }

    private void OnDisable()
    {
        health.OnHealthChanged -= UpdateHealthBar;
    }

    void UpdateHealthBar(float currentHealth, float maxHealth)
    {

        slider.value = currentHealth / maxHealth;

    }
}
