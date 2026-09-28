using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioClip menuMusic;

    // Müziğin çalacağı sahneler
    public List<string> menuScenes = new List<string> { "baslangic", "settings", "hakkinda" };

    private void Awake()
    {
        // Sahneler arası TEK bir AudioManager kalmasını sağla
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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (musicSource != null && menuMusic != null)
        {
            musicSource.clip = menuMusic;
            musicSource.loop = true;
        }

        // İlk açılışta sesi %100 yap ve oynat
        if (musicSource != null)
        {
            musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1.0f);
            musicSource.mute = PlayerPrefs.GetInt("IsMuted", 0) == 1;
            
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Sahne değiştiğinde listede var mı bak
        if (menuScenes.Contains(scene.name))
        {
            if (musicSource != null && !musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
        else
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }
    }

    // UI Slider ve Toggle doğrudan bu metotları çağıracak
    public void SetVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
            PlayerPrefs.SetFloat("MusicVolume", volume);
        }
    }

    public void SetMute(bool isMuted)
    {
        if (musicSource != null)
        {
            musicSource.mute = isMuted;
            PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        }
    }
}