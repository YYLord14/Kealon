using UnityEngine;
using UnityEngine.UI;

public class MusicVolumeController : MonoBehaviour
{
    [Header("Müzik ve Slider Ayarları")]
    public AudioSource menuMusic; // Sahnedeki müzik objesi
    private Slider volumeSlider;

    void Awake()
    {
        // Bu script'in takılı olduğu Slider bileşenini otomatik al
        volumeSlider = GetComponent<Slider>();
    }

    void Start()
    {
        if (volumeSlider != null)
        {
            // Slider min-max değerlerini ayarla (0 = Tam sessiz, 1 = Full ses)
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;

            // Oyun başladığında slider fullde olsun (%100)
            volumeSlider.value = 1f;

            // Slider her kaydırıldığında SesGuncelle metodunu çalıştır
            volumeSlider.onValueChanged.AddListener(SesGuncelle);
        }

        if (menuMusic != null)
        {
            menuMusic.volume = 1f; // Başlangıçta müziği full yap
        }
    }

    // Slider hareket ettikçe çalışan fonksiyon
    public void SesGuncelle(float yeniSesSeviyesi)
    {
        if (menuMusic != null)
        {
            menuMusic.volume = yeniSesSeviyesi;
        }
    }
}