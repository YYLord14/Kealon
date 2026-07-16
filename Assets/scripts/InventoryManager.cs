using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Envanter Ayarları")]
    public Transform inventoryBar;    // Hiyerarşideki inventorybar nesnesi[cite: 2]
    public Image[] slots;             // 8 adet slotun Image bileşenleri[cite: 2]
    
    private int currentSlotIndex = 0; // Şu an seçili olan slot (0-7 arası)[cite: 2]
    private bool[] isFull;            // Slotların dolu olup olmadığını tutar[cite: 2]
    private Sprite[] emptySlotSprites; // Slotların boş halindeki kahverengi kutu resimlerini saklar[cite: 2]

    private void Awake()
    {
        DontDestroyOnLoad(gameObject); //[cite: 2]
        if (Instance == null) 
        {
            Instance = this; //[cite: 2]
        }
        else 
        {
            Destroy(gameObject); //[cite: 2]
        }
    }

    void Start()
    {
        isFull = new bool[slots.Length]; //[cite: 2]
        emptySlotSprites = new Sprite[slots.Length]; //[cite: 2]

        // Oyun başında her slotun kendi orijinal kahverengi resmini hafızaya kaydediyoruz[cite: 2]
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                emptySlotSprites[i] = slots[i].sprite; //[cite: 2]
            }
        }

        HighlightCurrentSlot(); //[cite: 2]
    }

    void Update()
    {
        // Fare tekerleği (Scroll) ile slotlar arası geçiş[cite: 2]
        float scroll = Input.GetAxis("Mouse ScrollWheel"); //[cite: 2]
        if (scroll > 0f)
        {
            currentSlotIndex = (currentSlotIndex + 1) % slots.Length; //[cite: 2]
            HighlightCurrentSlot(); //[cite: 2]
        }
        else if (scroll < 0f)
        {
            currentSlotIndex = (currentSlotIndex - 1 + slots.Length) % slots.Length; //[cite: 2]
            HighlightCurrentSlot(); //[cite: 2]
        }

        // Klavye sayı tuşları (1-8) ile slot seçimi[cite: 2]
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) //[cite: 2]
            {
                currentSlotIndex = i; //[cite: 2]
                HighlightCurrentSlot(); //[cite: 2]
            }
        }
    }

    void HighlightCurrentSlot()
    {
        // Seçili slotu belli etmek için rengini değiştiriyoruz[cite: 2]
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                if (i == currentSlotIndex)
                {
                    slots[i].color = new Color(1f, 0.5f, 0.5f); // Seçili slotu hafif kırmızımsı yapar[cite: 2]
                }
                else
                {
                    slots[i].color = Color.white; // Seçili olmayanlar kendi orijinal renginde kalır[cite: 2]
                }
            }
        }
    }

    // Yerdeki eşya tıklandığında çalışan fonksiyon[cite: 2]
    public void AddItem(Sprite itemSprite)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // Eğer bu slot boşsa[cite: 2]
            if (!isFull[i])
            {
                isFull[i] = true; //[cite: 2]
                slots[i].sprite = itemSprite; // Doğrudan kahverengi kutunun resmini kerpeten yapıyoruz[cite: 2]
                
                Debug.Log(itemSprite.name + " başarıyla " + (i + 1) + ". slota eklendi!"); //[cite: 2]
                return; // Eşyayı yerleştirdik, döngüden çık[cite: 2]
            }
        }

        Debug.LogWarning("Envanter tamamen dolu!"); //[cite: 2]
    }

    // YENİ EKLEDİĞİMİZ SİLME FONKSİYONU:
    // Resim adına göre envanterde tarama yapar, bulursa o slotu boşaltıp eski haline getirir.
    public void EsyaSil(string silinecekGorselAdi)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // Slot doluysa ve o slotun içindeki görselin ismi aradığımız isimle eşleşiyorsa
            if (isFull[i] && slots[i].sprite != null && slots[i].sprite.name == silinecekGorselAdi)
            {
                isFull[i] = false; // Slotu artık boş olarak işaretle
                slots[i].sprite = emptySlotSprites[i]; // Start'ta hafızaya aldığımız boş kahverengi resmi geri koy
                
                Debug.Log(silinecekGorselAdi + " envanterden başarıyla silindi ve slot temizlendi!");
                return; // Silme işlemi tamamlandığı için döngüyü sonlandır
            }
        }

        Debug.Log(silinecekGorselAdi + " envanterde bulunamadığı için silme işlemi yapılmadı.");
    }

    // Yeni eklenen arama fonksiyonu:
    // Slotları tarar ve belirtilen isimde bir sprite yüklü mü kontrol eder.
    public bool HasItem(string arananGorselAdi)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // Slot doluysa, sprite boş değilse ve sprite ismi aradığımız isimle uyuşuyorsa
            if (isFull[i] && slots[i].sprite != null && slots[i].sprite.name == arananGorselAdi)
            {
                return true; // Eşya bulundu!
            }
        }
        return false; // Tüm slotlar tarandı ama bulunamadı.
    }
}