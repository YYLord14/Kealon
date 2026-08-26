using UnityEngine;

public class BulmacaKontrol : MonoBehaviour
{
    [Header("Tamamlanması Gereken 3 Nesne (Renkli/Aktif Halleri)")]
    public GameObject nesne1;
    public GameObject nesne2;
    public GameObject nesne3;

    [Header("Ödül / Açılacak Harita")]
    public GameObject harita; // Hepsİ tamamlanınca açılacak olan harita objesi

    private bool haritaAcildi = false;

    void Start()
    {
        // Başlangıçta haritanın kapalı olduğundan emin olalım (isteğe bağlı)
        if (harita != null)
        {
            harita.SetActive(false);
        }
    }

    void Update()
    {
        // Eğer harita zaten açıldıysa tekrar kontrol edip yormaya gerek yok
        if (haritaAcildi) return;

        // 3 nesnenin de sahneye gelip gelmediğini kontrol et
        if (NesnelerTamamMi())
        {
            HaritayiGoster();
        }
    }

    bool NesnelerTamamMi()
    {
        // Nesnelerin atanmış olduğundan ve aktif (görünür) olduklarından emin oluyoruz
        bool b1 = nesne1 != null && nesne1.activeSelf;
        bool b2 = nesne2 != null && nesne2.activeSelf;
        bool b3 = nesne3 != null && nesne3.activeSelf;

        return b1 && b2 && b3;
    }

    void HaritayiGoster()
    {
        haritaAcildi = true;

        if (harita != null)
        {
            harita.SetActive(true); // Haritayı görünür yap
            Debug.Log("Tüm görev eşyaları teslim edildi, harita açıldı!");
        }
        else
        {
            Debug.LogWarning("Harita objesi atanmamış!");
        }
    }
}