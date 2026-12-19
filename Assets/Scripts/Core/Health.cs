using UnityEngine;
using System;

public class Health : MonoBehaviour
{

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead;
    public event Action<Health> OnDeath;
    public event Action<float, float> OnHealthChanged;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth -= damage;

        currentHealth = Mathf.Max(0f, currentHealth);
        Debug.Log(this.name + " nesnesinin canı " + currentHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if(currentHealth <= 0f)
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
