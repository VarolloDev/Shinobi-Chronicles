using UnityEngine;

public class WaveManagerAdvanced : MonoBehaviour
{
    [Header("Ondas")]
    public GameObject[] wave1;
    public GameObject[] wave2;
    public GameObject[] wave3;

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

        StartWave(wave);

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

            default:
                return null;
        }
    }

    void StartWave(GameObject[] wave)
    {
        if (wave == null)
            return;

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

        Debug.Log("Todas as ondas avançadas foram concluídas!");

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "WaveManagerAdvanced: Portal não foi configurado."
            );
        }

        enabled = false;
    }
}