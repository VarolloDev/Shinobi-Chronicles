using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Ataque Normal")]
    public Transform attackPoint;
    public float attackRange = 1.2f;
    public int attackDamage = 25;
    public float normalAttackCooldown = 0.4f;
    public LayerMask enemyLayers;

    [Header("Jutsu")]
    public GameObject jutsuPrefab;
    public Transform firePoint;
    public float jutsuSpeed = 8f;
    public float jutsuCooldown = 0.8f;

    private float nextJutsuTime;
    private float nextNormalAttackTime;

    private PlayerChakra chakra;

    void Awake()
    {
        chakra = GetComponent<PlayerChakra>();
    }

    void Update()
    {
        // Ataque normal - tecla J
        if (Input.GetKeyDown(KeyCode.J) &&
            Time.time >= nextNormalAttackTime)
        {
            NormalAttack();

            nextNormalAttackTime = Time.time + normalAttackCooldown;

            PlayPlayerAttackSound();
        }

        // Jutsu - tecla K
        if (Input.GetKeyDown(KeyCode.K) &&
            Time.time >= nextJutsuTime)
        {
            if (JutsuAttack())
            {
                nextJutsuTime = Time.time + jutsuCooldown;

                PlayPlayerJutsuSound();
            }
        }
    }

    void NormalAttack()
    {
        if (attackPoint == null)
        {
            Debug.LogWarning("PlayerAttack: Attack Point não foi configurado.");
            return;
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayers
        );

        foreach (Collider2D enemy in hitEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
    }

    bool JutsuAttack()
    {
        if (chakra == null)
        {
            Debug.LogWarning("PlayerAttack: PlayerChakra não encontrado.");
            return false;
        }

        if (jutsuPrefab == null)
        {
            Debug.LogWarning("PlayerAttack: Jutsu Prefab não foi configurado.");
            return false;
        }

        if (firePoint == null)
        {
            Debug.LogWarning("PlayerAttack: Fire Point não foi configurado.");
            return false;
        }

        // Verifica e gasta chakra.
        if (!chakra.UseChakra())
        {
            return false;
        }

        // Descobre para qual lado o jogador está virado.
        float direction = Mathf.Sign(transform.localScale.x);

        if (direction == 0)
        {
            direction = 1f;
        }

        // Cria o projétil.
        Quaternion rotation = direction > 0
            ? Quaternion.identity
            : Quaternion.Euler(0f, 180f, 0f);

        GameObject projectile = Instantiate(
            jutsuPrefab,
            firePoint.position,
            rotation
        );

        Rigidbody2D projectileRb = projectile.GetComponent<Rigidbody2D>();

        if (projectileRb != null)
        {
            projectileRb.velocity = new Vector2(
                direction * jutsuSpeed,
                0f
            );
        }

        return true;
    }

    void PlayPlayerAttackSound()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.playerAttack
            );
        }
    }

    void PlayPlayerJutsuSound()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.playerJutsu
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}