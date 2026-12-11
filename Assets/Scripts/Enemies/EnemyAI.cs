
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movimento")]
    [Min(0f)]
    public float moveSpeed = 2f;

    [Min(0f)]
    public float chaseRange = 5f;

    [Min(0f)]
    public float attackRange = 1f;

    [Tooltip("Diferenca vertical maxima para o inimigo atacar.")]
    [Min(0f)]
    public float verticalAttackRange = 1f;

    [Header("Combate")]
    [Min(0)]
    public int damage = 10;

    [Min(0.1f)]
    public float attackCooldown = 1.5f;

    [Header("Direcao do Sprite")]
    [Tooltip("Marque se o sprite original olha para a direita.")]
    public bool spriteFacesRight = true;

    [Header("Estado")]
    public bool canChase = true;
    public bool canAttack = true;

    private Transform player;
    private Rigidbody2D rb;
    private Health playerHealth;

    private float nextAttackTime;
    private bool isDead = false;

    private float originalScaleX;

    public bool IsDead => isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        originalScaleX = Mathf.Abs(transform.localScale.x);

        if (originalScaleX <= 0f)
        {
            originalScaleX = 1f;
        }
    }

    private void Start()
    {
        FindPlayer();
    }

    private void Update()
    {
        if (isDead)
        {
            StopHorizontalMovement();
            return;
        }

        // Tenta encontrar o jogador novamente caso
        // ele ainda nao exista ou tenha sido recriado.
        if (player == null)
        {
            FindPlayer();

            if (player == null)
            {
                StopHorizontalMovement();
                return;
            }
        }

        if (playerHealth == null)
        {
            playerHealth = player.GetComponent<Health>();
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        float horizontalDistance = Mathf.Abs(
            player.position.x - transform.position.x
        );

        float verticalDistance = Mathf.Abs(
            player.position.y - transform.position.y
        );

        // O inimigo olha para o jogador.
        UpdateFacingDirection();

        // Ataca quando o jogador esta dentro do alcance.
        if (horizontalDistance <= attackRange &&
            verticalDistance <= verticalAttackRange)
        {
            Attack();
        }
        // Persegue enquanto o jogador estiver no alcance.
        else if (canChase && distance <= chaseRange)
        {
            Chase();
        }
        // Para quando o jogador estiver longe.
        else
        {
            Patrol();
        }
    }

    private void FixedUpdate()
    {
        // A movimentacao e aplicada no Rigidbody2D.
        // A logica de decisao permanece no Update.
    }

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            player = null;
            playerHealth = null;
            return;
        }

        player = playerObject.transform;

        playerHealth = playerObject.GetComponent<Health>();
    }

    private void Patrol()
    {
        // Por enquanto, o inimigo fica parado
        // quando o jogador esta fora do alcance.
        StopHorizontalMovement();
    }

    private void Chase()
    {
        if (rb == null || player == null)
            return;

        float direction = Mathf.Sign(
            player.position.x - transform.position.x
        );

        if (direction == 0f)
            return;

        rb.velocity = new Vector2(
            direction * moveSpeed,
            rb.velocity.y
        );
    }

    private void Attack()
    {
        StopHorizontalMovement();

        if (!canAttack)
            return;

        if (playerHealth == null)
        {
            playerHealth = player.GetComponent<Health>();

            if (playerHealth == null)
                return;
        }

        if (Time.time < nextAttackTime)
            return;

        // O proximo ataque so fica disponivel
        // depois do intervalo configurado.
        nextAttackTime = Time.time + attackCooldown;

        playerHealth.TakeDamage(damage);
    }

    private void UpdateFacingDirection()
    {
        if (player == null)
            return;

        float direction = player.position.x - transform.position.x;

        if (Mathf.Abs(direction) < 0.01f)
            return;

        Vector3 scale = transform.localScale;

        if (spriteFacesRight)
        {
            scale.x = direction > 0f
                ? originalScaleX
                : -originalScaleX;
        }
        else
        {
            scale.x = direction > 0f
                ? -originalScaleX
                : originalScaleX;
        }

        transform.localScale = scale;
    }

    private void StopHorizontalMovement()
    {
        if (rb == null)
            return;

        rb.velocity = new Vector2(
            0f,
            rb.velocity.y
        );
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0)
            return;

        // Este metodo permite que outros scripts
        // avisem a IA que o inimigo foi derrotado.
        // A vida do inimigo sera integrada
        // ao script de Health dos inimigos.
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        canChase = false;
        canAttack = false;

        StopHorizontalMovement();

        if (rb != null)
        {
            rb.simulated = false;
        }

        Debug.Log("Inimigo derrotado: " + gameObject.name, this);

        Destroy(gameObject);
    }
}