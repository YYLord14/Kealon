using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Envanter Ayarları")]
    public Transform inventoryBar;    // Hiyerarşideki inventorybar nesnesi
    public Image[] slots;             // 8 adet slotun Image bileşenleri
    
    private int currentSlotIndex = 0; // Şu an seçili olan slot (0-7 arası)
    private bool[] isFull;            // Slotların dolu olup olmadığını tutar
    private Sprite[] emptySlotSprites; // Slotların boş halindeki kahverengi kutu resimlerini saklar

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
        emptySlotSprites = new Sprite[slots.Length];

        // Oyun başında her slotun kendi orijinal kahverengi resmini hafızaya kaydediyoruz
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                emptySlotSprites[i] = slots[i].sprite;
            }
        }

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

    // Yerdeki eşya tıklandığında çalışan fonksiyon
    public void AddItem(Sprite itemSprite)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // Eğer bu slot boşsa
            if (!isFull[i])
            {
                isFull[i] = true;
                slots[i].sprite = itemSprite; // Doğrudan kahverengi kutunun resmini kerpeten yapıyoruz
                
                Debug.Log(itemSprite.name + " başarıyla " + (i + 1) + ". slota eklendi!");
                return; // Eşyayı yerleştirdik, döngüden çık
            }
        }

        Debug.LogWarning("Envanter tamamen dolu!");
    }
}