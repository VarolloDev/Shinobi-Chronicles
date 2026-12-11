using UnityEngine;

public class KillZone : MonoBehaviour
{
    [Header("Dano da Zona")]
    public int damage = 9999;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Health health = other.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}