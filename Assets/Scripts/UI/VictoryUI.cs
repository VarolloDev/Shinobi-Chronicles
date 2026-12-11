using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryUI : MonoBehaviour
{
    private bool returningToMenu = false;

    public void BackToMenu()
    {
        if (returningToMenu)
            return;

        returningToMenu = true;

        Time.timeScale = 1f;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.confirm
            );
        }

        SceneManager.LoadScene("MainMenu");
    }
}