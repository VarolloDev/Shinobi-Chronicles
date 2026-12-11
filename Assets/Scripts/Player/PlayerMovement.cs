
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    [Min(0f)]
    public float moveSpeed = 5f;

    [Min(0f)]
    public float jumpForce = 7f;

    [Header("Direcao do personagem")]
    [Tooltip("Marque se o sprite original do jogador olha para a direita.")]
    public bool spriteFacesRight = true;

    [Header("Pulo")]
    [Tooltip("Tempo extra para pular depois de sair de uma plataforma.")]
    [Min(0f)]
    public float coyoteTime = 0.12f;

    [Tooltip("Tempo que o comando de pulo fica armazenado antes de aterrissar.")]
    [Min(0f)]
    public float jumpBufferTime = 0.12f;

    [Header("Detectar inimigos")]
    public LayerMask enemyLayers;

    [Min(0f)]
    public float enemyDetectionRange = 6f;

    [Tooltip("Intervalo entre as verificacoes de inimigos.")]
    [Min(0.02f)]
    public float enemyDetectionInterval = 0.1f;

    private Rigidbody2D rb;

    private float moveInput;
    private float originalScaleX;

    private float lastGroundedTime;
    private float lastJumpPressedTime;
    private float nextEnemyDetectionTime;

    private bool isGrounded;
    private bool facingRight;

    private Transform nearestEnemy;

    public bool IsGrounded => isGrounded;
    public bool IsFacingRight => facingRight;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        originalScaleX = Mathf.Abs(transform.localScale.x);

        if (originalScaleX <= 0f)
        {
            originalScaleX = 1f;
        }

        facingRight = spriteFacesRight;

        UpdateSpriteDirection(facingRight);
    }

    private void Update()
    {
        // Recebe o movimento horizontal.
        moveInput = Input.GetAxisRaw("Horizontal");

        // Se o jogador estiver andando, prioriza a direcao do movimento.
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            SetFacingDirection(moveInput > 0f);
        }
        else
        {
            // Quando estiver parado, procura o inimigo mais proximo.
            UpdateEnemyFacing();
        }

        // Guarda o comando de pulo.
        if (Input.GetButtonDown("Jump"))
        {
            lastJumpPressedTime = Time.time;
        }

        // Permite pular mesmo pouco depois de sair da plataforma.
        bool canJump =
            Time.time - lastGroundedTime <= coyoteTime;

        bool jumpBuffered =
            Time.time - lastJumpPressedTime <= jumpBufferTime;

        if (canJump && jumpBuffered)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        // Aplica o movimento horizontal.
        rb.velocity = new Vector2(
            moveInput * moveSpeed,
            rb.velocity.y
        );
    }

    private void CheckGround(Collision2D collision)
	{
    foreach (ContactPoint2D contact in collision.contacts)
    {
        if (contact.normal.y > 0.5f)
			{
				isGrounded = true;
				lastGroundedTime = Time.time;
				return;
			}
		}
	}
	
	private void OnCollisionEnter2D(Collision2D collision)
	{
		CheckGround(collision);
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		CheckGround(collision);
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		isGrounded = false;
	}

    private void Jump()
    {
        // Impede que o mesmo comando gere varios pulos.
        lastJumpPressedTime = -999f;
        lastGroundedTime = -999f;
        isGrounded = false;

        rb.velocity = new Vector2(
            rb.velocity.x,
            jumpForce
        );

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.playerJump
            );
        }
    }

    private void UpdateEnemyFacing()
    {
        if (Time.time < nextEnemyDetectionTime)
            return;

        nextEnemyDetectionTime =
            Time.time + enemyDetectionInterval;

        // Procura inimigos dentro do alcance.
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            enemyDetectionRange,
            enemyLayers
        );

        nearestEnemy = null;

        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            if (enemy == null)
                continue;

            // Ignora inimigos derrotados.
            Health enemyHealth = enemy.GetComponentInParent<Health>();

            if (enemyHealth != null && enemyHealth.IsDead())
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }

        // Vira para o inimigo mais proximo.
        if (nearestEnemy != null)
        {
            float direction =
                nearestEnemy.position.x - transform.position.x;

            if (Mathf.Abs(direction) > 0.01f)
            {
                SetFacingDirection(direction > 0f);
            }
        }
    }

    private void SetFacingDirection(bool lookRight)
    {
        if (facingRight == lookRight)
            return;

        facingRight = lookRight;

        UpdateSpriteDirection(facingRight);
    }

    private void UpdateSpriteDirection(bool lookRight)
    {
        Vector3 scale = transform.localScale;

        if (spriteFacesRight)
        {
            scale.x = lookRight
                ? originalScaleX
                : -originalScaleX;
        }
        else
        {
            scale.x = lookRight
                ? -originalScaleX
                : originalScaleX;
        }

        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        // Alcance de deteccao dos inimigos.
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            enemyDetectionRange
        );
    }
}
