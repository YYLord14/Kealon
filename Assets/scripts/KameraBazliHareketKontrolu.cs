using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, sadece belirli bir kamera aktifken hareket etmesini istediğiniz objelere (örneğin NPC'ler veya özel engeller) ekleyin.
2. Inspector'da 'seciliKamera' kısmına, objenin hareketine izin verecek kamerayı sürükleyin.
3. 'hareketBilesenleri' listesine objenin üzerinde bulunan ve kapatılıp açılacak hareket scriptlerini ekleyin.
4. 'rigidbody2D' kısmına objenin Rigidbody2D bileşenini eklerseniz, kamera kapandığında fiziksel hareketleri de dondurulur.
*/
public class KameraBazliHareketKontrolu : MonoBehaviour
{
    [Header("Kamera Seçimi")]
    [Tooltip("Bu kamera aktif olduğunda nesne hareket edebilsin.")]
    public GameObject seciliKamera;

    [Header("Hareket Eden Bileşenler")]
    [Tooltip("Kontrol edilecek hareket scriptlerini buraya sürükleyin.")]
    public MonoBehaviour[] hareketBilesenleri = new MonoBehaviour[0];

    [Header("Fizik Ayarı")]
    [Tooltip("Eğer nesne Rigidbody2D kullanıyorsa, kamera değiştiğinde fiziksel hareketi aktif/pasif yapar.")]
    public Rigidbody2D rigidbody2D;

    private bool hareketAktif;
    private RigidbodyType2D ilkBodyType;
    private bool ilkBodyTypeKaydedildi;

    private void Awake()
    {
        KaydetIlkDurum();
        GuncelleDurum();
    }

    private void OnEnable()
    {
        GuncelleDurum();
    }

    private void Update()
    {
        GuncelleDurum();
    }

    public void GuncelleDurum()
    {
        bool kameraAktif = KameraAktifMi();
        SetHareketDurumu(kameraAktif);
    }

    public void SetHareketDurumu(bool aktif)
    {
        if (hareketAktif == aktif)
        {
            return;
        }

        hareketAktif = aktif;

        foreach (MonoBehaviour hareketBileseni in hareketBilesenleri)
        {
            if (hareketBileseni != null)
            {
                hareketBileseni.enabled = aktif;
            }
        }

        if (rigidbody2D != null)
        {
            if (aktif)
            {
                rigidbody2D.simulated = true;
                if (ilkBodyTypeKaydedildi)
                {
                    rigidbody2D.bodyType = ilkBodyType;
                }
            }
            else
            {
                rigidbody2D.velocity = Vector2.zero;
                rigidbody2D.angularVelocity = 0f;
                rigidbody2D.simulated = false;
            }
        }
    }

    private bool KameraAktifMi()
    {
        if (seciliKamera != null)
        {
            if (CameraManager.Instance != null)
            {
                return CameraManager.Instance.KameraAktifMi(seciliKamera);
            }

            return seciliKamera.activeInHierarchy;
        }

        if (Camera.main != null)
        {
            return Camera.main.gameObject.activeInHierarchy;
        }

        return true;
    }

    private void KaydetIlkDurum()
    {
        if (rigidbody2D != null)
        {
            ilkBodyType = rigidbody2D.bodyType;
            ilkBodyTypeKaydedildi = true;
        }
    }
}
