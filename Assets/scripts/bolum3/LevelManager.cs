using System.Collections.Generic;
using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Sahnede "LevelManager" adında boş (Empty) bir GameObject oluşturun.2. Bu scripti (LevelManager.cs) o boş GameObject'in içine sürükleyip bırakın.3. Unity Inspector penceresinde bu objeye tıkladığınızda "kapilar" (Doors) adında bir liste göreceksiniz.4. Bu listeye '+' ikonuna basarak yeni kapılar ekleyin.5. Her kapı için:
   - Kapi Objesi: Kapının kendisi (sahnedeki GameObject)
   - Gerekli Esya: Kapıyı açmak için gereken eşyanın resmi (Sprite). Eğer boş (None) bırakılırsa hiçbir şey gerekmez.- Esyayi Tuket: Eğer işaretliyse, kapı açılınca eşyadan 1 adet silinir.- Hedef Kamera: Bu kapı açıldığında geçiş yapılacak kamera objesi
   - Door Controller: Kapının açık/kapalı görsel durumunu tutan script (DoorController).6. Kapıya tıklama (PlayerInteraction vb.) ayarlarken, LevelManager.Instance.KapiyiAcmayiDene(kapıObjesi) çağrısı yapın.*/

[System.Serializable]
public class DoorData
{

    public GameObject kapiObjesi;
    [Tooltip("Kapıyı açmak için gereken eşyalar listesi. Boş bırakırsanız hiçbir eşya gerekmez.")]
    public List<Sprite> gerekliEsyalar = new List<Sprite>(); 
    [Tooltip("Eğer işaretliyse, kapı açıldığında listedeki her eşyadan 1'er adet silinir.")]
    public bool esyalariTuket = false;
    public Camera hedefKamera;
    public GameObject hedefArayuz; // (Opsiyonel) Bu kapıya girince açılacak olan Canvas/UI objesi
    public DoorController doorController; // Açık/kapalı görseli için
}

[System.Serializable]
public class InteractableObjectData
{
    public GameObject esyaObjesi;
    [Tooltip("Etkileşime girmek için gereken eşyalar listesi. Boş bırakırsanız eşya gerekmez.")]
    public List<Sprite> gerekliEsyalar = new List<Sprite>();
    [Tooltip("Eğer işaretliyse, objeyle etkileşime girildiğinde listedeki eşyalar envanterden 1'er adet silinir.")]
    public bool esyalariTuket = false;
    public Camera hedefKamera;
    public GameObject hedefArayuz; // (Opsiyonel) Bu eşyaya girince açılacak olan Canvas/UI objesi
}

[System.Serializable]
public class CameraCanvasBaglantisi
{
    [Tooltip("Geçiş yapılacak hedef kamera")]
    public Camera kamera;
    [Tooltip("Bu kameraya geçildiğinde otomatik açılacak Canvas")]
    public GameObject canvas;
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Bölüm Kapıları ve Kilitleri")]
    public List<DoorData> kapilar = new List<DoorData>();

    [Header("İçine Girilecek/Yakınlaşılacak Eşyalar")]
    public List<InteractableObjectData> etkilesimliEsyalar = new List<InteractableObjectData>();


    [Header("Otomatik Kamera-Canvas Bağlantıları")]
    [Tooltip("Hangi kameraya geçilirse onun Canvas'ını açar, diğerlerini kapatır.")]
    public List<CameraCanvasBaglantisi> kameraCanvasBaglantilari = new List<CameraCanvasBaglantisi>();

    [Header("Açıp Kapanacak Canvaslar")]
    public GameObject oyunBasindaAcikKalacakCanvas;
    public GameObject[] oyunBasindaKapanacakCanvaslar;

    [Header("Genel Ayarlar")]
    public Camera anaKamera; // Oyunun normal (Main) kamerası
    public GameObject oyuncuObjesi; // Hareketini durduracağımız karakter
    
    private void Start()
    {
        if (oyunBasindaAcikKalacakCanvas != null)
        {
            oyunBasindaAcikKalacakCanvas.SetActive(true);
        }
        
        // Klasik yöntemle kapatılanlar
        if (oyunBasindaKapanacakCanvaslar != null)
        {
            foreach (GameObject canvas in oyunBasindaKapanacakCanvaslar)
            {
                if (canvas != null)
                {
                    canvas.SetActive(false);
                }
            }
        }

        // Kamera bağlantısı olan canvasları oyun başında ana kameraya göre ayarla
        foreach (var baglanti in kameraCanvasBaglantilari)
        {
            if (baglanti.canvas != null && baglanti.kamera != null)
            {
                // Sadece ana kameraya bağlı olanları aç, gerisini kapat
                baglanti.canvas.SetActive(baglanti.kamera == anaKamera);
            }
        }
    }
    private void Awake()
    {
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
    /// Bir kapıya tıklandığında bu fonksiyonu çağırın. 
    /// </summary>
    public void KapiyiAcmayiDene(GameObject tiklananKapi)
    {
        DoorData kapi = kapilar.Find(d => d.kapiObjesi == tiklananKapi);

        if (kapi == null)
        {
            Debug.LogWarning("Kapı LevelManager listesinde bulunamadı: " + tiklananKapi.name);
            return;
        }

        // Kapı zaten açıksa (Puzzle bitmişse) direkt gir
        if (kapi.doorController != null && kapi.doorController.bulmacaBitti)
        {
            if (kapi.hedefArayuz != null)
            {
                kapi.hedefArayuz.SetActive(true);
            }
            KamerayaGec(kapi.hedefKamera);
            return;
        }

        // Eşya gerekmiyor mu VEYA gerekli eşyaların hepsi envanterde var mı?
        bool esyaGerekmiyor = (kapi.gerekliEsyalar == null || kapi.gerekliEsyalar.Count == 0);
        bool tumEsyalarVar = true;

        if (!esyaGerekmiyor && InventoryManager.Instance != null)
        {
            foreach (Sprite esya in kapi.gerekliEsyalar)
            {
                if (esya != null && !InventoryManager.Instance.HasItem(esya.name))
                {
                    tumEsyalarVar = false;
                    break; // Biri bile yoksa kapı açılamaz
                }
            }
        }

        if (esyaGerekmiyor || tumEsyalarVar)
        {
            // Eğer eşyalar tüketilecekse herbirinden 1 adet sil
            if (tumEsyalarVar && kapi.esyalariTuket)
            {
                foreach (Sprite esya in kapi.gerekliEsyalar)
                {
                    if (esya != null)
                        InventoryManager.Instance.RemoveItemAmount(esya.name, 1);
                }
            }

            if (kapi.hedefArayuz != null)
            {
                kapi.hedefArayuz.SetActive(true);
            }
            if (kapi.doorController != null) kapi.doorController.BulmacaTamamlandi();
            KamerayaGec(kapi.hedefKamera);
            Debug.Log(kapi.kapiObjesi.name + " başarıyla açıldı!");
        }
        else
        {
            Debug.Log(kapi.kapiObjesi.name + " için gerekli eşya eksik!");
        }
    }

    /// <summary>
    /// Bir eşyaya (yakınlaşılacak/içine girilecek) tıklandığında bu fonksiyonu çağırın. 
    /// </summary>
    public void EsyayaYaklasmayiDene(GameObject tiklananEsya)
    {
        if (tiklananEsya == null)
        {
            Debug.LogError("EsyayaYaklasmayiDene çağrıldı ancak gönderilen eşya (GameObject) 'Boş/Null'! Unity'de objenin 'Etkilesime Girilince' eventinde parametre kutusuna objenin kendisini sürüklediğinizden emin olun.");
            return;
        }

        InteractableObjectData esya = etkilesimliEsyalar.Find(e => e.esyaObjesi == tiklananEsya);

        if (esya == null)
        {
            Debug.LogWarning("Eşya LevelManager listesinde bulunamadı: " + tiklananEsya.name);
            return;
        }

        // Eşya gerekmiyor mu VEYA gerekli eşyaların hepsi var mı?
        bool esyaGerekmiyor = (esya.gerekliEsyalar == null || esya.gerekliEsyalar.Count == 0);
        bool tumEsyalarVar = true;

        if (!esyaGerekmiyor && InventoryManager.Instance != null)
        {
            foreach (Sprite gereklilik in esya.gerekliEsyalar)
            {
                if (gereklilik != null && !InventoryManager.Instance.HasItem(gereklilik.name))
                {
                    tumEsyalarVar = false;
                    break;
                }
            }
        }

        if (esyaGerekmiyor || tumEsyalarVar)
        {
            // Eğer eşya tüketilecekse herbirinden 1 adet sil
            if (tumEsyalarVar && esya.esyalariTuket)
            {
                foreach (Sprite gereklilik in esya.gerekliEsyalar)
                {
                    if (gereklilik != null)
                        InventoryManager.Instance.RemoveItemAmount(gereklilik.name, 1);
                }
            }

            if (esya.hedefArayuz != null)
            {
                esya.hedefArayuz.SetActive(true);
            }
            KamerayaGec(esya.hedefKamera);
            Debug.Log(esya.esyaObjesi.name + " objesine yaklaşıldı/içine girildi!");
        }
        else
        {
            Debug.Log(esya.esyaObjesi.name + " için gerekli eşya eksik!");
        }
    }

    /// <summary>
    /// Odadaki bulmaca bitip de tekrar koridora/ana oyuna dönüleceğinde bu fonksiyonu çağırın.
    /// </summary>
    public void AnaKamerayaDon()
    {
        // Geri dönerken açık kalmış olabilecek tüm eşya arayüzlerini (Canvas) kapatıyoruz
        foreach (var esya in etkilesimliEsyalar)
        {
            if (esya.hedefArayuz != null)
            {
                esya.hedefArayuz.SetActive(false);
            }
        }

        // Aynı işlemi kapılar için de yapıyoruz
        foreach (var kapi in kapilar)
        {
            if (kapi.hedefArayuz != null)
            {
                kapi.hedefArayuz.SetActive(false);
            }
        }

        KamerayaGec(anaKamera, false);
    }

    /// <summary>
    /// Sadece butondan vs. kameraya geçmek için (Unity Event desteği için tek parametreli)
    /// </summary>
    public void KamerayaGecButonIcin(Camera hedefKamera)
    {
        KamerayaGec(hedefKamera, true);
    }

    /// <summary>
    /// Hedef kameraya geçiş yapar ve eski kameraları kapatır.
    /// Dışarıdaki scriptlerden (veya butonlardan) direkt çağrılabilir.
    /// </summary>
    public void KamerayaGec(Camera hedefKamera, bool oyuncuyuKilitle = true)
    {
        if (hedefKamera == null)
        {
            Debug.LogWarning("Hedef kamera atanmamış! Geçiş iptal edildi.");
            return;
        }

        // Tüm aktif kameraları kapat (Hedef kamera hariç)
        Camera[] tumKameralar = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera kam in tumKameralar)
        {
            if (kam != hedefKamera)
            {
                kam.gameObject.SetActive(false);
                kam.enabled = false;
            }
        }

        // Hedef kamerayı aç
        hedefKamera.gameObject.SetActive(true);
        hedefKamera.enabled = true;

        // Kamera-Canvas Otomatik Bağlantılarını Kontrol Et
        foreach (var baglanti in kameraCanvasBaglantilari)
        {
            if (baglanti.canvas != null && baglanti.kamera != null)
            {
                // Eğer bu bağlantının kamerası şu an açılan kameraysa Canvas'ı aktif yap, değilse kapat
                baglanti.canvas.SetActive(baglanti.kamera == hedefKamera);
            }
        }

        // Oyuncu hareketini duruma göre kilitle veya aç
        if (oyuncuObjesi != null)
        {
            Playermovement hareketScripti = oyuncuObjesi.GetComponent<Playermovement>();
            if (hareketScripti != null)
            {
                hareketScripti.canMove = !oyuncuyuKilitle; // İçeri girerken kilitler (false), Ana kameraya dönerken açar (true)
            }
        }
    }
}
