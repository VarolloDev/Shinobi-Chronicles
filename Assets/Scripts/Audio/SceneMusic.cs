
using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [Header("Musica da Cena")]
    public AudioClip music;

    [Header("Reproducao")]
    public bool playOnStart = true;

    private void Start()
    {
        if (!playOnStart)
        {
            return;
        }

        PlaySceneMusic();
    }

    public void PlaySceneMusic()
    {
        if (AudioManager.instance == null)
        {
            Debug.LogWarning(
                "SceneMusic: AudioManager nao foi encontrado na cena."
            );

            return;
        }

        if (music == null)
        {
            Debug.LogWarning(
                "SceneMusic: Nenhuma musica foi atribuida neste objeto.",
                gameObject
            );

            return;
        }

        AudioManager.instance.PlayMusic(music);
    }
}