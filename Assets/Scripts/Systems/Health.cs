using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Health : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 100;
    public int CurrentHealth { get; private set; }

    [Header("Invencibilidade")]
    public float invincibleTime = 0.5f;

    [Header("Knockback")]
    public float knockbackForce = 5f;

    private bool isInvincible = false;
    private bool isDead = false;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Collider2D col;

    void Awake()
    {
        CurrentHealth = Mathf.Max(1, maxHealth);

        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        if (isInvincible)
            return;

        if (damage <= 0)
            return;

        PlayDamageSound();

        CurrentHealth -= damage;
        CurrentHealth = Mathf.Max(CurrentHealth, 0);

        ApplyKnockback();

        if (CurrentHealth <= 0)
        {
            Die();
            return;
        }

        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(Invincibility());
        }
    }

    void PlayDamageSound()
    {
        if (AudioManager.instance == null)
            return;

        if (CompareTag("Player"))
        {
            if (AudioManager.instance.playerHit != null)
            {
                AudioManager.instance.PlaySFX(
                    AudioManager.instance.playerHit
                );
            }
        }
        else
        {
            if (AudioManager.instance.enemyHit != null)
            {
                AudioManager.instance.PlaySFX(
                    AudioManager.instance.enemyHit
                );
            }
        }
    }

    void ApplyKnockback()
    {
        if (rb == null)
            return;

        // O jogador não pode usar a própria posição
        // para calcular seu knockback.
        if (CompareTag("Player"))
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        Vector2 direction =
            (transform.position - player.transform.position).normalized;

        if (direction == Vector2.zero)
            return;

        rb.AddForce(
            direction * knockbackForce,
            ForceMode2D.Impulse
        );
    }

    IEnumerator Invincibility()
    {
        isInvincible = true;

        float blinkTime = 0.1f;
        float elapsedTime = 0f;

        while (elapsedTime < invincibleTime)
        {
            if (sr != null)
            {
                sr.enabled = !sr.enabled;
            }

            yield return new WaitForSeconds(blinkTime);

            elapsedTime += blinkTime;
        }

        if (sr != null)
        {
            sr.enabled = true;
        }

        isInvincible = false;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (col != null)
        {
            col.enabled = false;
        }

        if (CompareTag("Player"))
        {
            Invoke(nameof(RestartLevel), 1f);
        }
        else
        {
            Destroy(gameObject, 0.2f);
        }
    }

    void RestartLevel()
    {
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public bool IsDead()
    {
        return isDead;
    }

    public bool IsInvincible()
    {
        return isInvincible;
    }

    public float GetHealthPercentage()
    {
        if (maxHealth <= 0)
            return 0f;

        return (float)CurrentHealth / maxHealth;
    }
}