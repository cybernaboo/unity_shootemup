using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip playerShootSound;
    [SerializeField] private AudioClip playerExplosionSound;
    [SerializeField] private AudioClip enemyExplosionSound;

    [Header("Music Settings")]
    [SerializeField] private AudioClip[] musicTracks;
    [SerializeField] private bool shuffleMusic = true;

    private List<int> musicPlaylist = new List<int>();
    private int currentMusicIndex = 0;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        SetupMusicSources();
        InitializeMusicPlaylist();
        PlayNextMusic();
    }

    private void SetupMusicSources()
    {
        // Créer les AudioSources si elles n'existent pas
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = false;
            musicSource.playOnAwake = false;
            musicSource.volume = 0.5f;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = 0.7f;
            // IMPORTANT : ignorer le timeScale pour que les sons se jouent même en pause
            sfxSource.ignoreListenerPause = true;
        }
    }

    private void InitializeMusicPlaylist()
    {
        if (musicTracks == null || musicTracks.Length == 0)
        {
            Debug.LogWarning("Aucune musique assignée à l'AudioManager!");
            return;
        }

        // Créer une playlist avec tous les indices
        musicPlaylist.Clear();
        for (int i = 0; i < musicTracks.Length; i++)
        {
            musicPlaylist.Add(i);
        }

        // Mélanger la playlist si activé
        if (shuffleMusic)
        {
            ShufflePlaylist();
        }

        currentMusicIndex = 0;
    }

    private void ShufflePlaylist()
    {
        // Algorithme de Fisher-Yates pour mélanger
        for (int i = musicPlaylist.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = musicPlaylist[i];
            musicPlaylist[i] = musicPlaylist[j];
            musicPlaylist[j] = temp;
        }
    }

    private void PlayNextMusic()
    {
        if (musicTracks == null || musicTracks.Length == 0 || musicPlaylist.Count == 0)
            return;

        // Jouer la musique courante
        int trackIndex = musicPlaylist[currentMusicIndex];
        if (musicTracks[trackIndex] != null)
        {
            musicSource.clip = musicTracks[trackIndex];
            musicSource.Play();
            Debug.Log($"Lecture de la musique : {musicTracks[trackIndex].name}");
        }

        // Avancer dans la playlist
        currentMusicIndex++;

        // Si on arrive à la fin, remélanger et recommencer
        if (currentMusicIndex >= musicPlaylist.Count)
        {
            currentMusicIndex = 0;
            if (shuffleMusic)
            {
                ShufflePlaylist();
            }
        }
    }

    void Update()
    {
        // Passer à la musique suivante quand la courante se termine
        if (musicSource != null && !musicSource.isPlaying && musicTracks != null && musicTracks.Length > 0)
        {
            PlayNextMusic();
        }
    }

    // Méthodes publiques pour jouer les sons
    public void PlayPlayerShoot()
    {
        if (playerShootSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(playerShootSound, 0.5f);
        }
    }

    public void PlayPlayerExplosion()
    {
        if (playerExplosionSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(playerExplosionSound, 1.0f); // Volume max pour être sûr d'entendre
            Debug.Log("Son d'explosion du player joué !");
        }
        else
        {
            Debug.LogWarning($"PlayerExplosion: sound={playerExplosionSound != null}, sfxSource={sfxSource != null}");
        }
    }

    public void PlayEnemyExplosion()
    {
        if (enemyExplosionSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(enemyExplosionSound, 0.6f);
        }
    }

    // Contrôles de volume
    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
            musicSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
            sfxSource.volume = Mathf.Clamp01(volume);
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void PauseMusic()
    {
        if (musicSource != null)
            musicSource.Pause();
    }

    public void ResumeMusic()
    {
        if (musicSource != null)
            musicSource.UnPause();
    }
}
