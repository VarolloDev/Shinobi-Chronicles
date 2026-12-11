using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Barras")]
    public Slider healthBar;
    public Slider chakraBar;

    private Health playerHealth;
    private PlayerChakra playerChakra;

    private GameObject player;

    void Start()
    {
        FindPlayer();
        SetupBars();
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();

            if (player == null)
                return;
        }

        UpdateBars();
    }

    void FindPlayer()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        playerHealth = player.GetComponent<Health>();
        playerChakra = player.GetComponent<PlayerChakra>();
    }

    void SetupBars()
    {
        if (playerHealth != null && healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = playerHealth.maxHealth;
            healthBar.value = playerHealth.CurrentHealth;
        }

        if (playerChakra != null && chakraBar != null)
        {
            chakraBar.minValue = 0;
            chakraBar.maxValue = playerChakra.maxChakra;
            chakraBar.value = playerChakra.CurrentChakra;
        }
    }

    void UpdateBars()
    {
        if (playerHealth != null && healthBar != null)
        {
            healthBar.value = playerHealth.CurrentHealth;
        }

        if (playerChakra != null && chakraBar != null)
        {
            chakraBar.value = playerChakra.CurrentChakra;
        }
    }
}