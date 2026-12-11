using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Ondas")]
    public GameObject[] wave1Enemies;
    public GameObject[] wave2Enemies;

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

        if (currentWave == 1)
        {
            StartWave(wave1Enemies);
            waitingForWaveClear = true;
        }
        else if (currentWave == 2)
        {
            StartWave(wave2Enemies);
            waitingForWaveClear = true;
        }
        else
        {
            FinishCombat();
        }
    }

    void StartWave(GameObject[] enemies)
    {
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

    bool AllEnemiesDefeated()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length == 0;
    }

    void FinishCombat()
    {
        if (completed)
            return;

        completed = true;

        Debug.Log("Todas as ondas concluídas!");

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning("WaveManager: Portal não foi configurado.");
        }

        enabled = false;
    }
}