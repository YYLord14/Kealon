using UnityEngine;

public class KapiKontrol : MonoBehaviour
{
    [Header("Gerekli Referanslar")]
    [Tooltip("Işık bulmacasının bağlı olduğu ana objeyi buraya sürükleyin.")]
    public AynaliIsikBulmacasi isikBulmacasi;

    [Header("Aktif Edilecek Obje")]
    [Tooltip("Yere düşecek olan anahtar objesini sürükleyin (Başlangıçta tiki kapalı/pasif olmalı).")]
    public GameObject anahtarObjesi;

    [Header("Pasif / Gizli Edilecek Obje")]
    [Tooltip("Kapıya tıklandığında gizlenecek/yok edilecek objeyi buraya sürükleyin (Örn: Kilit simgesi, kapı engeli vs.).")]
    public GameObject pasifEdilecekObje;

    private bool kapiTetiklendi = false;

    private void OnMouseDown()
    {
        // Kapı daha önce başarıyla tetiklendiyse tekrar çalışmasın
        if (kapiTetiklendi) return;

        // Işık hedefe ulaştı mı kontrol et
        if (isikBulmacasi != null && isikBulmacasi.bulmacaCozuldu)
        {
            KapiMekanizmasiniCalistir();
        }
        else
        {
            Debug.Log("Kapı kilitli! Önce ışığı hedefe ulaştırmalısın.");
        }
    }

    private void KapiMekanizmasiniCalistir()
    {
        // 1. İstenen objeyi PASİF (görünmez) yapıyoruz
        if (pasifEdilecekObje != null)
        {
            pasifEdilecekObje.SetActive(false);
            Debug.Log(pasifEdilecekObje.name + " objesi pasif edildi/gizlendi.");
        }

        // 2. Pasif olan anahtar objesini AKTİF yapıp yere düşürüyoruz
        if (anahtarObjesi != null)
        {
            anahtarObjesi.SetActive(true);

            Rigidbody2D anahtarRb = anahtarObjesi.GetComponent<Rigidbody2D>();
            if (anahtarRb != null)
            {
                anahtarRb.bodyType = RigidbodyType2D.Dynamic;
                anahtarRb.gravityScale = 1f;
            }
            else
            {
                Debug.LogError("Anahtar objesinde Rigidbody 2D bulunamadı!");
            }
        }
        else
        {
            Debug.LogWarning("Anahtar objesi atanmamış!");
        }

        kapiTetiklendi = true;
        Debug.Log("Kapı tetiklendi: Anahtar düştü ve belirtilen obje pasif oldu!");
    }
}