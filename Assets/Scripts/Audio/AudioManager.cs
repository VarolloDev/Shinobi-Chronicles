
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Musicas")]
    public AudioClip menuMusic;
    public AudioClip obstacleMusic;
    public AudioClip combatMusic;
    public AudioClip bossMusic;
    public AudioClip victoryMusic;

    [Header("Sons do Jogador")]
    public AudioClip playerAttack;
    public AudioClip playerHit;
    public AudioClip playerJump;
    public AudioClip playerJutsu;

    [Header("Sons dos Inimigos")]
    public AudioClip enemyHit;

    [Header("Sons do Ambiente")]
    public AudioClip portalSFX;

    [Header("Sons da Interface")]
    public AudioClip buttonClick;
    public AudioClip confirm;
    public AudioClip error;

    [Header("Configuracao de Volume")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;

    [Range(0f, 1f)]
    public float musicVolume = 1f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private bool initialized = false;

    private void Awake()
    {
        // Impede que existam dois AudioManagers.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Mantem o AudioManager entre as cenas.
        DontDestroyOnLoad(gameObject);

        SetupAudioSources();
        LoadVolumeSettings();

        initialized = true;

        ApplyVolumes();
    }

    private void SetupAudioSources()
    {
        // Cria os AudioSources se nao estiverem configurados.
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        // Configuracao da musica.
        musicSource.playOnAwake = false;
        musicSource.loop = true;

        // Configuracao dos efeitos sonoros.
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
    }

    // =========================
    // MUSICA
    // =========================

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null)
        {
            return;
        }

        // Evita reiniciar a mesma musica.
        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (musicSource != null && musicSource.clip != null)
        {
            musicSource.UnPause();
        }
    }

    // =========================
    // EFEITOS SONOROS
    // =========================

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    // =========================
    // CONTROLE DE VOLUME
    // =========================

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);

        ApplyVolumes();
        SaveVolumeSettings();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        ApplyVolumes();
        SaveVolumeSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        ApplyVolumes();
        SaveVolumeSettings();
    }

    private void ApplyVolumes()
    {
        if (!initialized)
        {
            return;
        }

        if (musicSource != null)
        {
            musicSource.volume = masterVolume * musicVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = masterVolume * sfxVolume;
        }
    }

    // =========================
    // SALVAR E CARREGAR VOLUME
    // =========================

    private void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat(
            MasterVolumeKey, 1f);

        musicVolume = PlayerPrefs.GetFloat(
            MusicVolumeKey, 1f);

        sfxVolume = PlayerPrefs.GetFloat(
            SFXVolumeKey, 1f);
    }

    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat(
            MasterVolumeKey, masterVolume);

        PlayerPrefs.SetFloat(
            MusicVolumeKey, musicVolume);

        PlayerPrefs.SetFloat(
            SFXVolumeKey, sfxVolume);

        PlayerPrefs.Save();
    }
}