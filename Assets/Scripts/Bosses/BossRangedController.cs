using UnityEngine;

public class BossRangedController : MonoBehaviour
{
    [Header("Vida")]
    [Min(1)]
    public int maxHealth = 400;

    private int currentHealth;

    [Min(0.1f)]
    public float attackCooldown = 2f;

    [Min(0.1f)]
    public float enragedCooldown = 1.2f;

    private float timer;
    private bool enraged = false;
    private bool isDead = false;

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

        CheckEnrage();

        timer += Time.deltaTime;

        if (timer >= attackCooldown)
        {
            timer = 0f;
        }
    }

    private void CheckEnrage()
    {
        if (enraged || currentHealth > maxHealth / 2)
            return;

        enraged = true;
        attackCooldown = enragedCooldown;

        Debug.Log("Boss ranged entrou em furia!", this);
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        CheckEnrage();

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

        Debug.Log("Boss ranged derrotado!", this);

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