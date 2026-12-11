using UnityEngine;

public class EnduranceWaveManager : MonoBehaviour
{
    [Header("Ondas")]
    public GameObject[] wave1;
    public GameObject[] wave2;
    public GameObject[] wave3;
    public GameObject[] wave4;

    [Header("Portal")]
    public GameObject portal;

    private int currentWave = 0;
    private bool waitingForWaveClear = false;
    private bool completed = false;

    void Start()
    {
        StartNextWave();
    }

    void Update()
    {
        if (completed || !waitingForWaveClear)
            return;

        if (AllEnemiesDefeated())
        {
            waitingForWaveClear = false;
            StartNextWave();
        }
    }

    void StartNextWave()
    {
        currentWave++;

        GameObject[] wave = GetCurrentWave();

        if (wave == null)
        {
            FinishCombat();
            return;
        }

        ActivateWave(wave);

        waitingForWaveClear = true;
    }

    GameObject[] GetCurrentWave()
    {
        switch (currentWave)
        {
            case 1:
                return wave1;

            case 2:
                return wave2;

            case 3:
                return wave3;

            case 4:
                return wave4;

            default:
                return null;
        }
    }

    void ActivateWave(GameObject[] wave)
    {
        foreach (GameObject enemy in wave)
        {
            if (enemy != null)
            {
                enemy.SetActive(true);
            }
        }
    }

    bool AllEnemiesDefeated()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length == 0;
    }

    void FinishCombat()
    {
        completed = true;

        Debug.Log("Todas as ondas foram concluídas!");

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning("EnduranceWaveManager: Portal não foi configurado.");
        }

        enabled = false;
    }
}