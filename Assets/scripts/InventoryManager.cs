using UnityEngine;
using UnityEngine.UI;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Sahnede "InventoryManager" adında boş bir GameObject oluşturun veya mevcut yönetici objeye ekleyin.
2. Inspector üzerinden 'inventoryBar' kısmına envanter arayüzünüzü sürükleyin.
3. 'slots' kısmına envanterdeki resim (Image) objelerini, 'slotAmountTexts' kısmına ise adet sayılarını gösterecek TextMeshPro nesnelerini sırasıyla ekleyin.
4. Oyun içinde eşya eklemek için 'InventoryManager.Instance.AddItem(sprite)' çağrılır.
*/
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Envanter Ayarları")]
    public Transform inventoryBar;    
    public Image[] slots;             
    public TMPro.TextMeshProUGUI[] slotAmountTexts; // Eşya sayılarını gösterecek TextMeshPro UI objeleri
    
    private int currentSlotIndex = 0; 
    private bool[] isFull;            
    private int[] slotAmounts;        // Slotlardaki eşya sayıları
    private Sprite[] emptySlotSprites; 

    private void Awake()
    {
        DontDestroyOnLoad(gameObject); 
        if (Instance == null) 
        {
            Instance = this; 
        }
        else 
        {
            Destroy(gameObject); 
        }
    }

    void Start()
    {
        isFull = new bool[slots.Length]; 
        slotAmounts = new int[slots.Length];
        emptySlotSprites = new Sprite[slots.Length]; 

        // Oyun başında her slotun kendi orijinal kahverengi resmini hafızaya kaydediyoruz
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                emptySlotSprites[i] = slots[i].sprite; 
            }
        }

        SlotYazilariniGuncelle();
        HighlightCurrentSlot(); 
    }

    void Update()
    {
        // Fare tekerleği (Scroll) ile slotlar arası geçiş
        float scroll = Input.GetAxis("Mouse ScrollWheel"); 
        if (scroll > 0f)
        {
            currentSlotIndex = (currentSlotIndex + 1) % slots.Length; 
            HighlightCurrentSlot(); 
        }
        else if (scroll < 0f)
        {
            currentSlotIndex = (currentSlotIndex - 1 + slots.Length) % slots.Length; 
            HighlightCurrentSlot(); 
        }

        // Klavye sayı tuşları (1-8) ile slot seçimi
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) 
            {
                currentSlotIndex = i; 
                HighlightCurrentSlot(); 
            }
        }
    }

    void HighlightCurrentSlot()
    {
        // Seçili slotu belli etmek için rengini değiştiriyoruz
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                if (i == currentSlotIndex)
                {
                    slots[i].color = new Color(1f, 0.5f, 0.5f); // Seçili slotu hafif kırmızımsı yapar
                }
                else
                {
                    slots[i].color = Color.white; // Seçili olmayanlar kendi orijinal renginde kalır
                }
            }
        }
    }

    // Yerdeki eşya tıklandığında çalışan fonksiyon (Adet destekli)
    public void AddItem(Sprite itemSprite, int amount = 1)
    {
        // 1. Önce envanterde bu eşyadan zaten var mı diye kontrol et (varsa üzerine ekle)
        for (int i = 0; i < slots.Length; i++)
        {
            if (isFull[i] && slots[i].sprite != null && slots[i].sprite.name == itemSprite.name)
            {
                slotAmounts[i] += amount;
                SlotYazilariniGuncelle();
                Debug.Log(itemSprite.name + " objesinden " + amount + " adet daha eklendi. Toplam: " + slotAmounts[i]);
                return;
            }
        }

        // 2. Eşyadan yoksa, ilk bulduğu BOŞ slota yerleştir
        for (int i = 0; i < slots.Length; i++)
        {
            if (!isFull[i])
            {
                isFull[i] = true; 
                slots[i].sprite = itemSprite; 
                slotAmounts[i] = amount;
                
                SlotYazilariniGuncelle();
                Debug.Log(itemSprite.name + " başarıyla " + (i + 1) + ". slota (" + amount + " adet) eklendi!"); 
                return; 
            }
        }

        Debug.LogWarning("Envanter tamamen dolu!"); 
    }

    // İstenilen miktarda eşya siler. Miktar 0'a veya altına düşerse slotu tamamen temizler.
    public void RemoveItemAmount(string silinecekGorselAdi, int amount = 1)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (isFull[i] && slots[i].sprite != null && slots[i].sprite.name == silinecekGorselAdi)
            {
                slotAmounts[i] -= amount;

                // Eğer eşya sayısı 0 veya altına düştüyse slotu tamamen temizle
                if (slotAmounts[i] <= 0)
                {
                    isFull[i] = false;
                    slotAmounts[i] = 0;
                    slots[i].sprite = emptySlotSprites[i]; // Boş kahverengi resme dön
                    Debug.Log(silinecekGorselAdi + " envanterden tamamen silindi.");
                }
                else
                {
                    Debug.Log(silinecekGorselAdi + " objesinden " + amount + " adet silindi. Kalan: " + slotAmounts[i]);
                }

                SlotYazilariniGuncelle();
                return; 
            }
        }

        Debug.Log(silinecekGorselAdi + " envanterde bulunamadığı için silme işlemi yapılmadı.");
    }

    // Geriye dönük uyumluluk için eski silme fonksiyonu (Tümünü siler)
    public void EsyaSil(string silinecekGorselAdi)
    {
        RemoveItemAmount(silinecekGorselAdi, 9999); // Mevcut sayıyı sıfırlamak için büyük bir değer gönderiyoruz
    }

    // Slotları tarar ve belirtilen isimde bir sprite yüklü mü kontrol eder.
    public bool HasItem(string arananGorselAdi)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (isFull[i] && slots[i].sprite != null && slots[i].sprite.name == arananGorselAdi && slotAmounts[i] > 0)
            {
                return true; 
            }
        }
        return false; 
    }

    // Ekrandaki eşya adet (Stack) yazılarını günceller
    private void SlotYazilariniGuncelle()
    {
        if (slotAmountTexts == null || slotAmountTexts.Length != slots.Length)
        {
            return; // UI yazıları atanmamış veya eksikse hata vermesin
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slotAmountTexts[i] != null)
            {
                // Eğer slot doluysa ve sayısı 1'den büyükse yazıyı göster, yoksa gizle
                if (isFull[i] && slotAmounts[i] > 1)
                {
                    slotAmountTexts[i].gameObject.SetActive(true);
                    slotAmountTexts[i].text = slotAmounts[i].ToString();
                }
                else
                {
                    slotAmountTexts[i].gameObject.SetActive(false);
                }
            }
        }
    }
}