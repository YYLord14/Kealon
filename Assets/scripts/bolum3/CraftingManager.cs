using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/*
KULLANIM REHBERİ:
1. "CraftingManager" isminde boş bir GameObject oluşturup bu scripti atayın.
2. Bir Canvas içerisinde çarkı oluşturun (Ortasında buton, etrafında 3 eşya yuvası (Image)).
3. Çark objesini (RectTransform), 3 eşya yuvasını ve ortadaki butonu bu scripte Inspector'dan sürükleyin.
4. "Gerekli Esyalar" kısmına eşyaların resim isimlerini yazın (Örn: "sonuk_mesale", "kumas", "yag").
5. "Uretilecek Esya" kısmına üretilecek yanık meşalenin resmini (Sprite) atayın.
6. Ortadaki butona Unity Inspector (Button Component -> OnClick) üzerinden "CraftiBaslat" fonksiyonunu bağlayın.
7. Eğer eşyalardan biri eksikse "Eksik Eşya" uyarısı verir. Eksik baloncuğu objelerini de atayabilirsiniz.
*/
public class CraftingManager : MonoBehaviour
{
    [Header("UI Elemanları")]
    public RectTransform carkObjesi; // Dönecek olan ana çark objesi
    public Image[] slotlar = new Image[3]; // Çarkın etrafındaki 3 eşya yuvası
    public Button craftButonu; // Ortadaki düğme
    
    [Header("Eşya İsimleri (InventoryManager)")]
    public string[] gerekliEsyalar = new string[3]; // Örn: 0: meşale, 1: kumaş, 2: yağ
    public Sprite uretilecekEsya; // Çıkacak olan yanık meşale resmi

    [Header("Uyarı Baloncukları (Opsiyonel)")]
    public GameObject[] eksikEsyaBaloncuklari = new GameObject[3]; // Sırasıyla eksik olduğunda çıkacak baloncuklar

    private bool isCrafting = false;

    // Ortadaki butona tıklandığında (veya basılı tutulduğunda) çağrılacak
    public void CraftiBaslat()
    {
        if (isCrafting) return;

        // Önce envanterde eksik var mı kontrol et
        int eksikIndex = EksikEsyaKontrolu();
        if (eksikIndex != -1)
        {
            Debug.Log($"Eksik Eşya Var: {gerekliEsyalar[eksikIndex]}");
            StartCoroutine(EksikBaloncuguGoster(eksikIndex));
            return;
        }

        // Eksik yoksa animasyonu başlat
        StartCoroutine(CarkDondurmeAnimasyonu());
    }

    private int EksikEsyaKontrolu()
    {
        if (InventoryManager.Instance == null) return -1;

        for (int i = 0; i < gerekliEsyalar.Length; i++)
        {
            if (!InventoryManager.Instance.HasItem(gerekliEsyalar[i]))
            {
                return i; // Eksik olan eşyanın sırasını döndür
            }
        }
        return -1; // Eksik yok
    }

    private IEnumerator EksikBaloncuguGoster(int index)
    {
        if (index < eksikEsyaBaloncuklari.Length && eksikEsyaBaloncuklari[index] != null)
        {
            eksikEsyaBaloncuklari[index].SetActive(true);
            yield return new WaitForSeconds(2f);
            eksikEsyaBaloncuklari[index].SetActive(false);
        }
    }

    private IEnumerator CarkDondurmeAnimasyonu()
    {
        isCrafting = true;
        craftButonu.interactable = false;

        // Eşyaları çarkın yuvalarında (slotlarında) göster
        // (Gerçek oyunda Inventory'deki sprite'ları çekip buraya atayabilirsiniz)

        float gecenSure = 0f;
        float donmeSuresi = 2f;
        float toplamAci = 1080f; // 3 tur dönecek

        Vector3 baslangicAcisi = carkObjesi.localEulerAngles;

        while (gecenSure < donmeSuresi)
        {
            gecenSure += Time.deltaTime;
            float aci = Mathf.Lerp(0, toplamAci, gecenSure / donmeSuresi);
            carkObjesi.localEulerAngles = new Vector3(baslangicAcisi.x, baslangicAcisi.y, baslangicAcisi.z - aci);
            yield return null;
        }

        // Dönme bittiğinde üretilen eşyayı envantere ekle
        if (InventoryManager.Instance != null && uretilecekEsya != null)
        {
            // Eski eşyaları sil
            foreach (string esya in gerekliEsyalar)
            {
                InventoryManager.Instance.EsyaSil(esya);
            }

            // Yeni eşyayı ekle
            InventoryManager.Instance.AddItem(uretilecekEsya);
            Debug.Log("Crafting Başarılı! Eşyalar silindi, yanık meşale eklendi.");
        }

        // Slotları temizle vs.
        foreach (var slot in slotlar)
        {
            if (slot != null) slot.enabled = false;
        }

        isCrafting = false;
        craftButonu.interactable = true;
    }
}
