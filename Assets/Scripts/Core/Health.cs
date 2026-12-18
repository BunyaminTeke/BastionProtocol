using UnityEngine;

public class Health : MonoBehaviour
{

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead;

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

        if(currentHealth <= 0f)
        {
            Die();
        }

    }

    private void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " öldü!");
    }
}
