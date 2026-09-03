using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Sahnede boş bir GameObject oluşturun (örneğin "CameraManager") ve bu scripti içine sürükleyin.
2. Unity Inspector penceresinde "kameralar" listesine geçiş yapmak istediğiniz tüm kameraları ekleyin.
3. Başka bir scriptten kamerayı değiştirmek için 'CameraManager.Instance.KameraDegistir(indexNumarasi)' kodunu kullanın.
*/
public class CameraManager : MonoBehaviour
{
    // Singleton yapısı: Diğer scriptlerden kolayca "CameraManager.Instance" yazarak ulaşabilmek için
    public static CameraManager Instance { get; private set; }

    [Header("Sahnede Bulunan Kameralar")]
    [Tooltip("Sahnede geçiş yapmak istediğin tüm kameraları buraya sürükle.")]
    public GameObject[] kameralar;

    void Awake()
    {
        // Singleton kurulumu
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Belirtilen index numarasına sahip kamerayı açar, diğer tüm kameraları kapatır.
    /// </summary>
    public void KameraDegistir(int hedefKameraIndex)
    {
        if (kameralar == null || kameralar.Length == 0)
        {
            Debug.LogError("CameraManager: Kameralar listesi boş!");
            return;
        }

        if (hedefKameraIndex < 0 || hedefKameraIndex >= kameralar.Length)
        {
            Debug.LogError($"CameraManager: Geçersiz kamera indexi ({hedefKameraIndex})!");
            return;
        }

        // Tüm kameraları dolaş ve sadece hedef indextekini açık yap
        for (int i = 0; i < kameralar.Length; i++)
        {
            if (kameralar[i] != null)
            {
                kameralar[i].SetActive(i == hedefKameraIndex);
            }
        }

        Debug.Log($"Kamera değiştirildi. Aktif Kamera Indexi: {hedefKameraIndex}");
    }

    public bool KameraAktifMi(GameObject hedefKamera)
    {
        if (kameralar == null || kameralar.Length == 0)
        {
            return hedefKamera != null && hedefKamera.activeInHierarchy;
        }

        if (hedefKamera == null)
        {
            return false;
        }

        for (int i = 0; i < kameralar.Length; i++)
        {
            if (kameralar[i] == hedefKamera)
            {
                return kameralar[i].activeInHierarchy;
            }
        }

        return hedefKamera.activeInHierarchy;
    }
}