using UnityEngine;

public class ClearGate : MonoBehaviour
{
    [Header("Portal")]
    public GameObject portal;

    private bool completed = false;

    void Update()
    {
        if (completed)
            return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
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
            Debug.LogWarning("ClearGate: Portal não foi configurado.");
        }

        enabled = false;
    }
}