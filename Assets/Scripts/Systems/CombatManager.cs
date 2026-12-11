using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [Header("Portal")]
    public GameObject portal;

    private bool completed = false;

    void Update()
    {
        if (completed)
            return;

        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            FinishCombat();
        }
    }

    void FinishCombat()
    {
        completed = true;

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning("CombatManager: Portal não foi configurado.");
        }

        enabled = false;
    }
}