using UnityEngine;
using System;

public class Health : MonoBehaviour
{

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead;
    public event Action<Health> OnDeath;
    public event Action<float, float> OnHealthChanged;
    public static event Action<Health, float, bool> OnAnyDamageTaken;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0) return;

        float actualDamage = Mathf.Min(damage, currentHealth);

        currentHealth -= actualDamage;

        bool isKill = currentHealth <= 0f;

        Debug.Log(this.name + " nesnesinin canı " + currentHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        OnAnyDamageTaken?.Invoke(this, actualDamage, isKill);

        if (isKill)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        OnDeath?.Invoke(this);
        Debug.Log(gameObject.name + " öldü!");
    }
}
