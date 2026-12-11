using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private bool loadingGame = false;

    public void StartGame()
    {
        if (loadingGame)
            return;

        loadingGame = true;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.confirm
            );
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene("Level01");
    }

    public void QuitGame()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.confirm
            );
        }

        Debug.Log("Saindo do jogo...");

        Application.Quit();
    }
}