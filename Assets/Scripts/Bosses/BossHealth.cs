using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Vida")]
    [Min(1)]
    public int maxHealth = 300;

    private int currentHealth;
    private bool isDead = false;

	[Header("Portal")]
    public GameObject portal;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        float healthPercent = (float)currentHealth / maxHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "BossHealth: Nenhum portal foi atribuido.",
                this
            );
        }

        Destroy(gameObject);
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}