using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    [Header("Configuração da Queda")]
    public float delay = 0.5f;
    public float gravityScale = 2f;

    private Rigidbody2D rb;
    private bool isFalling = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // A plataforma começa parada.
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Evita que a plataforma gire quando cair.
        rb.freezeRotation = true;

        // Define a gravidade que será usada quando ela cair.
        rb.gravityScale = gravityScale;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isFalling)
            return;

        if (collision.collider.CompareTag("Player"))
        {
            isFalling = true;

            Invoke(nameof(Fall), delay);
        }
    }

    void Fall()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}