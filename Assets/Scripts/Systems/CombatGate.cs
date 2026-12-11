using UnityEngine;

public class CombatGate : MonoBehaviour
{
    [Header("Inimigos")]
    public GameObject[] enemies;

    [Header("Portal")]
    public GameObject portal;

    private bool combatStarted = false;
    private bool combatCompleted = false;

    void Update()
    {
        if (!combatStarted || combatCompleted)
            return;

        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            FinishCombat();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (combatStarted)
            return;

        StartCombat();
    }

    void StartCombat()
    {
        combatStarted = true;

        if (enemies == null)
            return;

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.SetActive(true);
            }
        }
    }

    void FinishCombat()
    {
        combatCompleted = true;

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning("CombatGate: Portal não foi configurado.");
        }

        enabled = false;
    }
}