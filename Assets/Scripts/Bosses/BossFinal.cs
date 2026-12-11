
using UnityEngine;

public class BossFinal : MonoBehaviour
{
    [Header("Vida")]
    [Min(1)]
    public int maxHealth = 300;

    private int currentHealth;

    [Min(0.1f)]
    public float phase1Cooldown = 2f;

    [Min(0.1f)]
    public float phase2Cooldown = 1.4f;

    [Min(0.1f)]
    public float phase3Cooldown = 0.9f;

    private int phase = 1;
    private float timer;
    private bool isDead = false;

    public int CurrentPhase => phase;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (isDead)
            return;

        UpdatePhase();

        timer += Time.deltaTime;

        if (timer >= GetAttackCooldown())
        {
            timer = 0f;
        }
    }

    private float GetAttackCooldown()
    {
        switch (phase)
        {
            case 1:
                return phase1Cooldown;

            case 2:
                return phase2Cooldown;

            case 3:
                return phase3Cooldown;

            default:
                return phase3Cooldown;
        }
    }

    private void UpdatePhase()
    {
        if (currentHealth <= maxHealth / 3 && phase < 3)
        {
            phase = 3;
            Debug.Log("Boss final entrou na fase 3!", this);
        }
        else if (currentHealth <= maxHealth * 2 / 3 && phase < 2)
        {
            phase = 2;
            Debug.Log("Boss final entrou na fase 2!", this);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        UpdatePhase();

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

        Debug.Log("Boss final derrotado!", this);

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