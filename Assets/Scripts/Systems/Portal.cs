using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [Header("Próxima Fase")]
    public string nextLevelName;

    private bool loadingLevel = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (loadingLevel)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (string.IsNullOrWhiteSpace(nextLevelName))
        {
            Debug.LogWarning(
                "Portal: Next Level Name não foi configurado."
            );

            return;
        }

        loadingLevel = true;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.portalSFX
            );
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(nextLevelName);
    }
}