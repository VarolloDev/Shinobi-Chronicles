using UnityEngine;

public class FourBossController : MonoBehaviour
{
    [Header("Ataque corpo a corpo")]
    [Min(0f)]
    public float moveSpeed = 2f;

    [Min(0f)]
    public float attackRange = 1.25f;

    [Min(0)]
    public int attackDamage = 20;

    [Min(0f)]
    public float dashDistance = 2f;

    [Header("Intervalos")]
    [Min(0.1f)]
    public float phase1Cooldown = 2.2f;

    [Min(0.1f)]
    public float phase2Cooldown = 1.8f;

    [Min(0.1f)]
    public float phase3Cooldown = 1.4f;

    [Min(0.1f)]
    public float phase4Cooldown = 1.1f;

    private int phase = 1;
    private float timer;
    private bool isDead = false;
    private Transform player;
    private Health playerHealth;

    public int CurrentPhase => phase;

    private void Update()
    {
        if (isDead)
            return;

        FindPlayer();
        ChasePlayer();

        timer += Time.deltaTime;

        if (timer < GetCooldown())
            return;

        timer = 0f;

        switch (phase)
        {
            case 1:
                AttackPlayer(attackDamage);
                break;

            case 2:
                DashAttack(attackDamage);
                break;

            case 3:
                LeapAttack();
                break;

            case 4:
                RageCombo();
                break;
        }
    }

    private float GetCooldown()
    {
        switch (phase)
        {
            case 1:
                return phase1Cooldown;

            case 2:
                return phase2Cooldown;

            case 3:
                return phase3Cooldown;

            case 4:
                return phase4Cooldown;

            default:
                return phase1Cooldown;
        }
    }

    private void FindPlayer()
    {
        if (player != null)
            return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            playerHealth = null;
            return;
        }

        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<Health>();
    }

    private void ChasePlayer()
    {
        if (player == null)
            return;

        float distance = player.position.x - transform.position.x;

        if (Mathf.Abs(distance) <= attackRange)
            return;

        float direction = Mathf.Sign(distance);
        Vector3 movement = Vector3.right * direction * moveSpeed * Time.deltaTime;
        transform.position += movement;
    }

    private void AttackPlayer(int damage)
    {
        if (player == null || playerHealth == null || !IsPlayerInRange())
            return;

        playerHealth.TakeDamage(damage);
    }

    private bool IsPlayerInRange()
    {
        return Mathf.Abs(player.position.x - transform.position.x) <= attackRange &&
            Mathf.Abs(player.position.y - transform.position.y) <= attackRange;
    }

    private void DashAttack(int damage)
    {
        if (player == null)
            return;

        float direction = Mathf.Sign(player.position.x - transform.position.x);
        transform.position += Vector3.right * direction * dashDistance;

        AttackPlayer(damage);
    }

    private void LeapAttack()
    {
        if (player == null)
            return;

        float direction = Mathf.Sign(player.position.x - transform.position.x);
        transform.position += Vector3.right * direction * dashDistance * 1.5f;
        AttackPlayer(attackDamage);
    }

    private void RageCombo()
    {
        DashAttack(attackDamage * 2);
    }

    public void SetPhase(int newPhase)
    {
        if (isDead)
            return;

        newPhase = Mathf.Clamp(newPhase, 1, 4);

        if (newPhase <= phase)
            return;

        phase = newPhase;
        timer = 0f;

        Debug.Log("FourBossController: Fase " + phase, this);
    }

    public void SetDead()
    {
        isDead = true;
    }
}