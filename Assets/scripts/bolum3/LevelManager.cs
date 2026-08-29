using UnityEngine;
using System.Collections.Generic;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Sahnede "LevelManager" adında boş (Empty) bir GameObject oluşturun.
2. Bu scripti (LevelManager.cs) o boş GameObject'in içine sürükleyip bırakın.
3. Unity Inspector penceresinde bu objeye tıkladığınızda "kapilar" (Doors) adında bir liste göreceksiniz.
4. Bu listeye '+' ikonuna basarak yeni kapılar ekleyin.
5. Her kapı için:
   - Kapi Objesi: Kapının kendisi (sahnedeki GameObject)
   - Gerekli Esya: Kapıyı açmak için gereken eşyanın resmi (Sprite). Eğer boş (None) bırakılırsa hiçbir şey gerekmez.
   - Hedef Kamera: Bu kapı açıldığında geçiş yapılacak kamera objesi
   - Door Controller: Kapının açık/kapalı görsel durumunu tutan script (DoorController).
6. Kapıya tıklama (PlayerInteraction vb.) ayarlarken, LevelManager.Instance.KapiyiAcmayiDene(kapıObjesi) çağrısı yapın.
*/

[System.Serializable]
public class DoorData
{
    public GameObject kapiObjesi; 
    public Sprite gerekliEsya; // None ise hiçbir şey gerekmez
    public Camera hedefKamera;
    public DoorController doorController; // Açık/kapalı görseli için
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Bölüm Kapıları ve Kilitleri")]
    public List<DoorData> kapilar = new List<DoorData>();

    public Camera anaKamera; // Oyunun normal (Main) kamerası
    public GameObject oyuncuObjesi; // Hareketini durduracağımız karakter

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
            KamerayaGec(kapi.hedefKamera);
            return;
        }

        // Eşya gerekmiyor mu VEYA gerekli eşya envanterde var mı?
        bool esyaGerekmiyor = kapi.gerekliEsya == null;
        bool envanterdeVar = !esyaGerekmiyor && Bolum3InventoryManager.Instance != null && Bolum3InventoryManager.Instance.HasItem(kapi.gerekliEsya.name);

        if (esyaGerekmiyor || envanterdeVar)
        {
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
    /// Odadaki bulmaca bitip de tekrar koridora/ana oyuna dönüleceğinde bu fonksiyonu çağırın.
    /// </summary>
    public void AnaKamerayaDon()
    {
        KamerayaGec(anaKamera, false);
    }

    /// <summary>
    /// Hedef kameraya geçiş yapar ve eski kameraları kapatır.
    /// </summary>
    private void KamerayaGec(Camera hedefKamera, bool oyuncuyuKilitle = true)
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
