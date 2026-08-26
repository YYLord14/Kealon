using UnityEngine;
using System.Collections.Generic;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Sahnede "LevelManager" adında boş (Empty) bir GameObject oluşturun.
2. Bu scripti (LevelManager.cs) o boş GameObject'in içine sürükleyip bırakın.
3. Unity Inspector penceresinde bu objeye tıkladığınızda "kapilar" (Doors) adında bir liste göreceksiniz.
4. Bu listeye '+' ikonuna basarak yeni kapılar ekleyin.
5. Her kapı için:
   - kapiAdi: Kapıyı tanımlayacak özel bir isim (Örn: "Zindan Kapısı")
   - gerekliEsya: Kapıyı açmak için gereken eşyanın tam adı (InventoryManager'daki resim adı)
   - hedefKamera: Bu kapı açıldığında geçiş yapılacak kamera objesi
6. Sahnede kapı olarak kullandığınız objelerin üzerine bir tıklama eventi ekleyerek veya ItemTiklama benzeri bir script içerisinden tıklandığında:
   LevelManager.Instance.KapiyiAcmayiDene("Zindan Kapısı"); 
   fonksiyonunu çağırarak tüm kilit ve kamera geçişi sürecini otomatik yönetebilirsiniz.
*/

[System.Serializable]
public class DoorData
{
    public string kapiAdi;
    public string gerekliEsya;
    public Camera hedefKamera;
    public bool acikMi = false;
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Bölüm Kapıları ve Kilitleri")]
    public List<DoorData> kapilar = new List<DoorData>();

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
    /// İstenilen eşya envanterde varsa kapıyı açar ve kamerayı değiştirir.
    /// </summary>
    public void KapiyiAcmayiDene(string acilacakKapiAdi)
    {
        DoorData kapi = kapilar.Find(d => d.kapiAdi == acilacakKapiAdi);

        if (kapi == null)
        {
            Debug.LogWarning("Böyle bir kapı bulunamadı: " + acilacakKapiAdi);
            return;
        }

        if (kapi.acikMi)
        {
            Debug.Log("Kapı zaten açık, içeri giriliyor.");
            KamerayaGec(kapi.hedefKamera);
            return;
        }

        // Eğer eşya gerekmiyorsa veya envanterde varsa
        if (string.IsNullOrEmpty(kapi.gerekliEsya) || (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(kapi.gerekliEsya)))
        {
            Debug.Log(kapi.kapiAdi + " başarıyla açıldı!");
            kapi.acikMi = true;
            KamerayaGec(kapi.hedefKamera);
        }
        else
        {
            Debug.Log(kapi.kapiAdi + " kapısını açmak için gerekli eşya yok: " + kapi.gerekliEsya);
        }
    }

    private void KamerayaGec(Camera yeniKamera)
    {
        if (yeniKamera == null) return;

        // Tüm kameraları kapat
        Camera[] tumKameralar = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera kam in tumKameralar)
        {
            kam.gameObject.SetActive(false);
        }

        // Sadece hedef kamerayı aç
        yeniKamera.gameObject.SetActive(true);
    }
}
