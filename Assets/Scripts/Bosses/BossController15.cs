
using UnityEngine;

public class BossController15 : MonoBehaviour
{
    [Header("Tempos das Fases")]
    [Min(0.1f)]
    public float phase1Cooldown = 2f;

    [Min(0.1f)]
    public float phase2Cooldown = 1.5f;

    [Min(0.1f)]
    public float phase3Cooldown = 1f;

    [Header("Avanco")]
    [Min(0f)]
    public float dashDistance = 3f;

    private int phase = 1;
    private float attackTimer;
    private bool isDead = false;

    public int CurrentPhase => phase;

    private void Update()
    {
        if (isDead)
            return;

        attackTimer += Time.deltaTime;

                if (attackTimer >= phase3Cooldown)
                    Dash();
    }

    private void Dash()
    {
        attackTimer = 0f;

        // Mantem o avanco relativo a posicao atual.
        transform.position += Vector3.left * dashDistance;
    }

    public void EnterPhase2()
    {
        if (isDead || phase >= 2)
            return;

        phase = 2;
        attackTimer = 0f;

        Debug.Log("Boss entrou na fase 2.", this);
    }

    public void EnterPhase3()
    {
        if (isDead || phase >= 3)
            return;

        phase = 3;
        attackTimer = 0f;

        Debug.Log("Boss entrou na fase 3.", this);
    }

    public void SetDead()
    {
        isDead = true;
    }
}