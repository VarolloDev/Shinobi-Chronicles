
using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [Header("Movimento")]
    [Min(0f)]
    public float speed = 6f;

    [Min(0.1f)]
    public float lifetime = 3f;

    [Header("Dano")]
    [Min(0)]
    public int damage = 10;

    private Vector2 direction;
    private bool initialized = false;

    private void Awake()
    {
        // A direcao inicial corresponde ao lado esquerdo
        // do objeto, como no script original.
        direction = -transform.right;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (!initialized)
        {
            transform.position +=
                (Vector3)(direction * speed * Time.deltaTime);
        }
        else
        {
            transform.position +=
                (Vector3)(direction * speed * Time.deltaTime);
        }
    }

    public void SetDirection(Vector2 newDirection)
    {
        if (newDirection.sqrMagnitude <= 0f)
            return;

        direction = newDirection.normalized;
        initialized = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        // A integracao do dano sera feita junto
        // com o script de vida do jogador.

        Destroy(gameObject);
    }
}