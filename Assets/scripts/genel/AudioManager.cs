using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source & Clips")]
    public AudioSource musicSource;
    public AudioClip menuMusic;

    private void Awake()
    {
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
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        if (musicSource != null && menuMusic != null)
        {
            musicSource.clip = menuMusic;
            musicSource.loop = true;
        }

        // Ses seviyesini yükle
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1.0f);
        bool isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;

        if (musicSource != null)
        {
            musicSource.volume = savedVolume;
            musicSource.mute = isMuted;
        }

        // İlk açılışta sahne baslangic ise müziği başlat
        KontrolEtVeCal(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        KontrolEtVeCal(scene.name);
    }

    private void KontrolEtVeCal(string sahneAdi)
    {
        if (musicSource == null) return;

        // Müzik SADECE 'baslangic' sahnesinde çalsın
        if (sahneAdi == "baslangic")
        {
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
        else
        {
            // Başka bir sahneye geçildiğinde anında durdur
            if (musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }
    }

    // UI Ayarları İçin Metotlar
    public void SetVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
            PlayerPrefs.SetFloat("MusicVolume", volume);
            PlayerPrefs.Save();
        }
    }

    public void SetMute(bool isMuted)
    {
        if (musicSource != null)
        {
            musicSource.mute = isMuted;
            PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}