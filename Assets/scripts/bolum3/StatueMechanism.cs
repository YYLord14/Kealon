using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

/*
KULLANIM REHBERİ (Heykel Mekanizması):
1. Tam ekran (veya oynanacak boyutta) bir UI Paneli oluşturun ve "StatueMechanism" scriptini ekleyin.
2. Sahnede 3 farklı panel (veya arka plan) hazırlayın:
   - Ön Yüz Paneli (Heykelin önü, sağ-sol oklar olacak)
   - Arka Yüz Paneli (Heykelin arkası, kapağa tıklama alanı olacak)
   - Kapak Yakın Çekim Paneli (Vidalar ve kablolar görünecek)
3. Bu 3 paneli scriptteki "HeykelOnPanel", "HeykelArkaPanel", "KapakPanel" kısımlarına sürükleyin.
4. "KapakPanel" içine 4 adet (veya kaç taneyse) vida koyun ve "vidalar" listesine ekleyin.
5. Tornavida ve Kerpeten isimlerini (InventoryManager'daki isimleri) ayarlayın.
6. Vidalar tıklandığında "VidayaTiklandi(vidaObjesi)" fonksiyonunu, Kablolar tıklandığında "KablolaraTiklandi()" fonksiyonunu çağırın.
7. Oklara basıldığında "ArkayiGoster()" veya "OnuGoster()" fonksiyonlarını tetikleyin.
8. Eksik alet olduğunda çıkacak baloncukları "eksikTornavidaBaloncugu" ve "eksikKerpetenBaloncugu" olarak atayın.
*/
public class StatueMechanism : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject heykelOnPanel;
    public GameObject heykelArkaPanel;
    public GameObject kapakPanel;

    [Header("Gereken Aletler")]
    public string tornavidaAdi = "tornavida";
    public string kerpetenAdi = "kerpeten";

    [Header("UI Uyarı Baloncukları")]
    public GameObject eksikTornavidaBaloncugu;
    public GameObject eksikKerpetenBaloncugu;

    [Header("Vida ve Kablolar")]
    public List<GameObject> vidalar;
    public GameObject kablolarObjesi; // Kesilecek kablo görseli
    
    [Header("Ödül")]
    public Sprite cikisAnahtariResmi; // Envantere eklenecek anahtar
    public int cikisAnahtariAdedi = 1; // Kaç adet verilecek
    public DoorController bagliKapi; // Bulmaca bitiminde açılacak kapı/durum

    // Durum Kayıtları
    private int sökülenVidaSayisi = 0;
    private bool vidalarSöküldü = false;
    private bool kablolarKesildi = false;

    private void Start()
    {
        // Başlangıçta sadece ön paneli göster
        OnuGoster();
        // Durumu geri yükle (Önceki girişlerden kaydedilmişse)
        DurumuGeriYukle();
    }

    public void OnuGoster()
    {
        heykelOnPanel.SetActive(true);
        heykelArkaPanel.SetActive(false);
        kapakPanel.SetActive(false);
    }

    public void ArkayiGoster()
    {
        heykelOnPanel.SetActive(false);
        heykelArkaPanel.SetActive(true);
        kapakPanel.SetActive(false);
    }

    public void KapagaYaklas()
    {
        heykelOnPanel.SetActive(false);
        heykelArkaPanel.SetActive(false);
        kapakPanel.SetActive(true);
    }

    public void VidayaTiklandi(GameObject vida)
    {
        if (vidalarSöküldü) return; // Zaten sökülmüş

        // Tornavida var mı?
        if (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(tornavidaAdi))
        {
            vida.SetActive(false);
            sökülenVidaSayisi++;

            if (sökülenVidaSayisi >= vidalar.Count)
            {
                vidalarSöküldü = true;
                Debug.Log("Tüm vidalar söküldü, kapak düştü!");
                
                // Tornavidayı envanterden sil
                InventoryManager.Instance.EsyaSil(tornavidaAdi);
                
                // Kapak düşme animasyonu vs. eklenebilir. Şimdilik kablolar görünür oluyor.
                kablolarObjesi.SetActive(true);
            }
        }
        else
        {
            StartCoroutine(BaloncukGoster(eksikTornavidaBaloncugu));
        }
    }

    public void KablolaraTiklandi()
    {
        if (!vidalarSöküldü) return; // Vidalar sökülmeden kablolar kesilemez
        if (kablolarKesildi) return; // Zaten kesildi

        // Kerpeten var mı?
        if (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(kerpetenAdi))
        {
            kablolarKesildi = true;
            Debug.Log("Kablolar Kesildi! Anahtar kazanıldı.");
            
            // Kerpeteni envanterden sil (İsterseniz silebilirsiniz, şimdilik siliyoruz)
            InventoryManager.Instance.EsyaSil(kerpetenAdi);

            // Anahtarı ver
            if (cikisAnahtariResmi != null)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasItem(cikisAnahtariResmi.name))
                {
                    InventoryManager.Instance.AddItem(cikisAnahtariResmi, cikisAnahtariAdedi);
                }
            }
            
            if (bagliKapi != null)
            {
                bagliKapi.BulmacaTamamlandi();
            }
        }
        else
        {
            StartCoroutine(BaloncukGoster(eksikKerpetenBaloncugu));
        }
    }

    private IEnumerator BaloncukGoster(GameObject baloncuk)
    {
        if (baloncuk != null)
        {
            baloncuk.SetActive(true);
            yield return new WaitForSeconds(2f);
            baloncuk.SetActive(false);
        }
    }

    private void DurumuGeriYukle()
    {
        // Eğer oyuncu panelden çıkıp tekrar girerse vidalar sökük kalsın
        if (vidalarSöküldü)
        {
            foreach (var vida in vidalar)
            {
                if (vida != null) vida.SetActive(false);
            }
            kablolarObjesi.SetActive(!kablolarKesildi);
        }
    }
}
