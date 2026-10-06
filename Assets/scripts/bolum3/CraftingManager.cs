using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class UretimEsyasi
{
    [Tooltip("Envanterde aranacak eşyanın adı")]
    public string esyaAdi;
    
    [Tooltip("Craft masasında (UI) görünecek resim")]
    public Sprite esyaResmi;
    
    [Tooltip("Resmin masadaki büyüklük çarpanı")]
    public float boyutCarpani = 1f;
    
    [HideInInspector] 
    public bool masayaKonulduMu = false; // Oyuncu bu eşyayı masaya yerleştirdi mi?
}

[System.Serializable]
public class UretimTarifi
{
    [Tooltip("Sadece Inspector'da düzeni sağlamak için tarifin adı (Oyunda gözükmez)")]
    public string tarifAdi = "Yeni Tarif";
    
    [Tooltip("Bu tarif için gereken eşyalar listesi")]
    public List<UretimEsyasi> gerekliEsyalar = new List<UretimEsyasi>();
    
    [Tooltip("Üretim sonucunda verilecek eşyanın adı")]
    public string sonucEsyaAdi;
    
    [Tooltip("Üretim sonucunda verilecek eşyanın resmi")]
    public Sprite sonucEsyaResmi;
}

/*
 * KULLANIM REHBERİ:
 * 1. "esyaYuvalari" kısmına envanterdeki slotları DEĞİL, Craft masasının UI'ındaki resim (Image) yuvalarını atayın.
 *    (Bu yuvalar sadece o anki tarifin istenen eşyalarını silüet olarak göstermek içindir).
 * 2. "esyaYuvaButonlari" kısmına bu yuvaların üzerindeki tıklanabilir Button'ları atayın.
 * 3. "eksikEsyaBaloncuguResmi" kısmına, baloncuk çıktığında içine eksik eşyanın resminin konacağı Image'ı atayın.
 * 4. Çark/Üretim animasyonu için oyuncu ortadaki "uretimButonu"na basar. (Eski çark objesi kaldırıldı, buton direkt işler).
 */
public class CraftingManager : MonoBehaviour
{
    #region UI Referansları
    [Header("Arayüz (UI) Bağlantıları")]
    [Tooltip("Crafting işleminin gerçekleşeceği ana Canvas paneli")]
    public Canvas uretimCanvasi;
    
    [Tooltip("Craft masası üzerindeki eşya resimlerinin konacağı UI yuvaları (Envanter DEĞİL, masadaki yuvalar)")]
    public Image[] esyaYuvalari;
    
    [Tooltip("Eşya yuvalarına tıklamayı sağlayan butonlar")]
    public Button[] esyaYuvaButonlari; 
    
    [Tooltip("Üretilecek nihai eşyanın gösterileceği yuva")]
    public Image sonucYuvasi; 
    
    [Tooltip("Tüm eşyalar konduğunda basılacak üretim butonu")]
    public Button uretimButonu; 
    
    [Tooltip("Sonraki tarife geçme butonu")]
    public Button sonrakiTarifButonu;
    
    [Tooltip("Önceki tarife geçme butonu")]
    public Button oncekiTarifButonu;
    #endregion

    #region Tarifler ve Veriler
    [Header("Üretim Tarifleri")]
    public List<UretimTarifi> tarifler = new List<UretimTarifi>();
    private int gecerliTarifIndeksi = 0;
    #endregion

    #region Efekt ve Baloncuk Referansları
    [Header("Efektler ve Uyarılar")]
    [Tooltip("Eşya eksik olduğunda çıkacak uyarı baloncugu objesi")]
    public GameObject eksikEsyaBaloncugu;
    
    [Tooltip("Uyarı baloncuğunun içinde eksik eşyanın resmini gösterecek Image componenti")]
    public Image eksikEsyaBaloncuguResmi;
    
    // Unity'de resmi koyulaştırmak (siyah-beyaz/silüet etkisi) için renkler
    private Color eksikRenk = new Color(0.15f, 0.15f, 0.15f, 1f); 
    private Color konulmusRenk = Color.white; 
    
    private bool uretimYapiliyorMu = false;
    #endregion

    #region Başlangıç ve Döngü Metotları
    private void Start()
    {
        ButonDinleyicileriniAyarla();
        
        // Eğer canvas baştan açıksa UI'ı güncelle
        if (uretimCanvasi != null && uretimCanvasi.gameObject.activeInHierarchy)
        {
            ArayuzuGuncelle();
        }
    }

    private void OnEnable()
    {
        // Script her aktif olduğunda (Canvas açıldığında vs.) UI'ı güncelle
        ArayuzuGuncelle();
    }

    private void ButonDinleyicileriniAyarla()
    {
        if (sonrakiTarifButonu != null) 
            sonrakiTarifButonu.onClick.AddListener(SonrakiTarif);
            
        if (oncekiTarifButonu != null) 
            oncekiTarifButonu.onClick.AddListener(OncekiTarif);
            
        if (uretimButonu != null) 
            uretimButonu.onClick.AddListener(UretimiBaslat);

        for (int i = 0; i < esyaYuvaButonlari.Length; i++)
        {
            int index = i; // Closure sorunu yaşamamak için yerel değişkene alıyoruz
            if (esyaYuvaButonlari[index] != null)
            {
                esyaYuvaButonlari[index].onClick.AddListener(() => YuvaTiklandi(index));
            }
        }
    }
    #endregion

    #region Tarif Değiştirme
    public void SonrakiTarif()
    {
        if (tarifler.Count <= 1 || uretimYapiliyorMu) return;
        
        gecerliTarifIndeksi = (gecerliTarifIndeksi + 1) % tarifler.Count;
        ArayuzuGuncelle();
    }

    public void OncekiTarif()
    {
        if (tarifler.Count <= 1 || uretimYapiliyorMu) return;
        
        gecerliTarifIndeksi--;
        if (gecerliTarifIndeksi < 0) 
            gecerliTarifIndeksi = tarifler.Count - 1;
            
        ArayuzuGuncelle();
    }
    #endregion

    #region UI ve Mantık Güncellemeleri
    public void ArayuzuGuncelle()
    {
        if (tarifler.Count == 0) return;

        UretimTarifi gecerliTarif = tarifler[gecerliTarifIndeksi];

        // Masadaki (UI'daki) slotları, seçili tarifin eşya sayısına göre ayarla
        for (int i = 0; i < esyaYuvalari.Length; i++)
        {
            if (i < gecerliTarif.gerekliEsyalar.Count)
            {
                YuvalariGoster(i, gecerliTarif.gerekliEsyalar[i]);
            }
            else
            {
                // Tariften arta kalan fazla UI yuvalarını gizle
                YuvalariGizle(i);
            }
        }

        // Sonuç eşyasını göster (Karanlık olarak)
        if (sonucYuvasi != null)
        {
            sonucYuvasi.sprite = gecerliTarif.sonucEsyaResmi;
            sonucYuvasi.color = eksikRenk; 
        }

        UretimHazirMiKontrolEt();
    }

    private void YuvalariGoster(int index, UretimEsyasi esya)
    {
        esyaYuvalari[index].gameObject.SetActive(true);
        if (esyaYuvaButonlari[index] != null) 
            esyaYuvaButonlari[index].gameObject.SetActive(true);
        
        esyaYuvalari[index].sprite = esya.esyaResmi;
        
        // Büyüklük (Scale) ayarı
        esyaYuvalari[index].transform.localScale = new Vector3(esya.boyutCarpani, esya.boyutCarpani, esya.boyutCarpani);

        // Masaya eklendiyse renkli, eklenmediyse siyah/beyaz(koyu) göster
        if (esya.masayaKonulduMu)
        {
            esyaYuvalari[index].color = konulmusRenk;
            if (esyaYuvaButonlari[index] != null) 
                esyaYuvaButonlari[index].interactable = false; // Zaten konuldu, tekrar tıklanamaz
        }
        else
        {
            esyaYuvalari[index].color = eksikRenk;
            if (esyaYuvaButonlari[index] != null) 
                esyaYuvaButonlari[index].interactable = true; // Konulmadı, tıklanabilir
        }
    }

    private void YuvalariGizle(int index)
    {
        esyaYuvalari[index].gameObject.SetActive(false);
        if (esyaYuvaButonlari[index] != null) 
            esyaYuvaButonlari[index].gameObject.SetActive(false);
    }
    #endregion

    #region Etkileşimler (Tıklama ve Üretim)
    private void YuvaTiklandi(int yuvaIndeksi)
    {
        if (tarifler.Count == 0 || uretimYapiliyorMu) return;
        
        UretimTarifi gecerliTarif = tarifler[gecerliTarifIndeksi];
        if (yuvaIndeksi >= gecerliTarif.gerekliEsyalar.Count) return;

        UretimEsyasi tiklananEsya = gecerliTarif.gerekliEsyalar[yuvaIndeksi];

        // Zaten masadaysa işlem yapma
        if (tiklananEsya.masayaKonulduMu) return;

        // Envanteri (InventoryManager) kontrol et
        if (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(tiklananEsya.esyaAdi))
        {
            // Eşyayı envanterden sil
            InventoryManager.Instance.EsyaSil(tiklananEsya.esyaAdi);
            
            // Masaya yerleştirilmiş olarak işaretle
            tiklananEsya.masayaKonulduMu = true;
            Debug.Log($"{tiklananEsya.esyaAdi} envanterden silindi ve craft masasına kondu.");
            
            ArayuzuGuncelle();
        }
        else
        {
            // Envanterde yoksa baloncuk göster
            Debug.Log($"Eksik Eşya: {tiklananEsya.esyaAdi}");
            StartCoroutine(EksikBaloncuguGoster(tiklananEsya.esyaResmi));
        }
    }

    private void UretimHazirMiKontrolEt()
    {
        if (tarifler.Count == 0 || uretimButonu == null) return;
        
        UretimTarifi gecerliTarif = tarifler[gecerliTarifIndeksi];
        bool hepsiKonulduMu = true;
        
        foreach (var esya in gecerliTarif.gerekliEsyalar)
        {
            if (!esya.masayaKonulduMu)
            {
                hepsiKonulduMu = false;
                break;
            }
        }

        // Tüm eşyalar masaya konmuşsa üret butonunu aktifleştir
        uretimButonu.interactable = hepsiKonulduMu && !uretimYapiliyorMu;
    }

    public void UretimiBaslat()
    {
        if (uretimYapiliyorMu) return;

        UretimTarifi gecerliTarif = tarifler[gecerliTarifIndeksi];

        // Güvenlik kontrolü: gerçekten hepsi masada mı?
        foreach (var esya in gecerliTarif.gerekliEsyalar)
        {
            if (!esya.masayaKonulduMu) return;
        }

        StartCoroutine(UretimAnimasyonu(gecerliTarif));
    }
    #endregion

    #region Animasyonlar (Coroutines)
    private IEnumerator UretimAnimasyonu(UretimTarifi tarif)
    {
        uretimYapiliyorMu = true;
        if (uretimButonu != null) 
            uretimButonu.interactable = false;

        Debug.Log("Crafting yapılıyor...");
        
        // Eskiden burada dönen çark vardı, silindi. Onun yerine 1.5 saniye animasyon süresi bekliyoruz.
        yield return new WaitForSeconds(1.5f); 

        // Sonuç eşyasını InventoryManager aracılığıyla envantere ekle
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(tarif.sonucEsyaResmi);
            Debug.Log($"Üretim Başarılı! {tarif.sonucEsyaAdi} envantere eklendi.");
        }

        // Üretim bittiği için masadaki eşyaları temizle (Yeni bir üretim yapılabilmesi için)
        foreach (var esya in tarif.gerekliEsyalar)
        {
            esya.masayaKonulduMu = false;
        }

        // Sonuç eşyasını üretildiğine dair masada renkli gösterelim
        if (sonucYuvasi != null) 
            sonucYuvasi.color = konulmusRenk;
            
        yield return new WaitForSeconds(1f);

        uretimYapiliyorMu = false;
        ArayuzuGuncelle();
    }

    private IEnumerator EksikBaloncuguGoster(Sprite eksikEsyaResmi)
    {
        if (eksikEsyaBaloncugu != null)
        {
            // Baloncuğun içindeki resmi eksik olan eşyanın resmiyle değiştir
            if (eksikEsyaBaloncuguResmi != null && eksikEsyaResmi != null)
            {
                eksikEsyaBaloncuguResmi.sprite = eksikEsyaResmi;
            }
            
            eksikEsyaBaloncugu.SetActive(true);
            yield return new WaitForSeconds(2f);
            eksikEsyaBaloncugu.SetActive(false);
        }
    }
    #endregion
}
