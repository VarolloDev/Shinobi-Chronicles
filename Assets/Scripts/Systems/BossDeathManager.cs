using UnityEngine;

public class BossDeathManager : MonoBehaviour
{
    [Header("Boss")]
    public GameObject boss;

    [Header("Portal")]
    public GameObject portal;

    private bool completed = false;

    void Update()
    {
        if (completed)
            return;

        if (boss == null)
        {
            ActivatePortal();
        }
    }

    void ActivatePortal()
    {
        completed = true;

        if (portal != null)
        {
            portal.SetActive(true);
        }
        else
        {
            Debug.LogWarning("BossDeathManager: Portal não foi configurado.");
        }
    }
}