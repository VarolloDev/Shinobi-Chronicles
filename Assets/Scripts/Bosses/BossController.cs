
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Vida")]
    [Min(1)]
    public int maxHealth = 300;

    private int currentHealth;

    [Header("Movimento")]
    [Min(0f)]
    public float moveSpeed = 1.8f;

    [Min(0f)]
    public float enragedSpeed = 3f;

    private bool enraged = false;
    private bool isDead = false;

    public bool IsDead => isDead;
    public bool IsEnraged => enraged;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (isDead)
            return;

        if (!enraged && currentHealth <= maxHealth / 2)
        {
            Enrage();
        }
    }

    private void Enrage()
    {
        if (enraged || isDead)
            return;

        enraged = true;
        moveSpeed = enragedSpeed;

        Debug.Log("Boss entrou em estado de furia!", this);
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (!enraged && currentHealth <= maxHealth / 2)
        {
            Enrage();
        }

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

        Debug.Log("Boss derrotado!", this);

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