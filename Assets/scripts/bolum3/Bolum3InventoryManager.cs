using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public Sprite itemIcon;
}

public class Bolum3InventoryManager : MonoBehaviour
{
    public static Bolum3InventoryManager Instance { get; private set; }

    [Header("UI Referansları")]
    public Canvas inventoryCanvas;
    public RectTransform backgroundRect;
    public Image backgroundImage;
    public GridLayoutGroup gridLayout;
    public GameObject slotPrefab;
    public Transform slotsContainer; // GridLayoutGroup'un olduğu obje

    [Header("Envanter Ayarları")]
    public Sprite inventoryBackgroundSprite;
    public int slotCount = 8;
    public Vector2 slotSize = new Vector2(64, 64);
    public Vector2 slotSpacing = new Vector2(12, 0); // Sadece yatayda boşluk

    [Header("Grid Boşluk (Padding) Ayarları")]
    public int soldanBosluk = 22;
    public int sagdanBosluk = 22;
    public int usttenBosluk = 24;
    public int alttanBosluk = 24;

    [Header("Kamera Ayarları")]
    public List<Camera> haricTutulanKameralar;

    private List<InventoryItem> mevcutEsyalar = new List<InventoryItem>();
    private List<Image> slotImages = new List<Image>();
    private bool isExpanded = false; // E tuşuna basılıp büyütüldü mü?

    [Header("Büyütme Ayarları")]
    public float normalOlcek = 1f;   // Normal boyutu (Örn: 1)
    public float buyutulmusOlcek = 2f; // E'ye basınca ne kadar büyüsün (Örn: 2 katı)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Başlangıçta Canvas'ı AÇIK bırak, ama normal (küçük) boyutta olsun
        if (inventoryCanvas != null)
        {
            inventoryCanvas.gameObject.SetActive(true);
        }
        
        if (backgroundRect != null)
        {
            backgroundRect.localScale = new Vector3(normalOlcek, normalOlcek, 1f);
        }
        isExpanded = false;

        KurulumuYap();
    }

    private void KurulumuYap()
    {
        // 1. Arkaplan hizalama ve boyut ayarları
        if (backgroundRect != null)
        {
            // Üst-orta (Top-Center) hizalama için Anchor ayarları
            backgroundRect.anchorMin = new Vector2(0.5f, 1f);
            backgroundRect.anchorMax = new Vector2(0.5f, 1f);
            backgroundRect.pivot = new Vector2(0.5f, 1f);
            backgroundRect.anchoredPosition = new Vector2(0, 0); // Kameranın tam tepesinde durması için

            // İstenen padding, slot ve spacing değerlerine göre toplam genişlik/yükseklik hesaplaması
            float genislik = soldanBosluk + sagdanBosluk + (slotCount * slotSize.x) + ((slotCount - 1) * slotSpacing.x);
            float yukseklik = usttenBosluk + alttanBosluk + slotSize.y;
            
            backgroundRect.sizeDelta = new Vector2(genislik, yukseklik);

            if (backgroundImage != null && inventoryBackgroundSprite != null)
            {
                backgroundImage.sprite = inventoryBackgroundSprite;
            }
        }

        // 2. Slots Container'ın Arkaplanı tam kaplaması için Anchor ayarları
        if (slotsContainer != null && slotsContainer is RectTransform slotsRect)
        {
            slotsRect.anchorMin = Vector2.zero; // Sol alt
            slotsRect.anchorMax = Vector2.one;  // Sağ üst
            slotsRect.offsetMin = Vector2.zero;
            slotsRect.offsetMax = Vector2.zero;
            slotsRect.pivot = new Vector2(0.5f, 0.5f);
        }

        // 3. Grid ayarlarını yap (Kullanıcının istediği boşluklar)
        if (gridLayout != null)
        {
            gridLayout.cellSize = slotSize;
            gridLayout.spacing = slotSpacing;
            gridLayout.padding = new RectOffset(soldanBosluk, sagdanBosluk, usttenBosluk, alttanBosluk);
            gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
            gridLayout.childAlignment = TextAnchor.UpperLeft;
        }

        // Slotları oluştur
        if (slotPrefab != null && slotsContainer != null)
        {
            for (int i = 0; i < slotCount; i++)
            {
                GameObject yeniSlot = Instantiate(slotPrefab, slotsContainer);
                Image slotIkon = yeniSlot.transform.Find("Icon").GetComponent<Image>();

                if (slotIkon != null)
                {
                    slotIkon.enabled = false; // Başlangıçta ikon yok
                    slotImages.Add(slotIkon);
                }
                else
                {
                    Debug.LogWarning("InventoryManager: Slot Prefab içinde 'Icon' adında bir obje bulunamadı!");
                }
            }
        }
        else
        {
            Debug.LogWarning("InventoryManager: Slot Prefab veya Slots Container atanmamış!");
        }
    }

    private void Update()
    {
        // E tuşu ile aç/kapat
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleInventory();
        }

        // Kamera Takibi
        KameraGuncelle();
    }

    private void ToggleInventory()
    {
        if (backgroundRect == null) return;

        // E'ye basılınca büyüt veya küçült
        isExpanded = !isExpanded;
        float hedefOlcek = isExpanded ? buyutulmusOlcek : normalOlcek;
        backgroundRect.localScale = new Vector3(hedefOlcek, hedefOlcek, 1f);
    }

    private void KameraGuncelle()
    {
        if (inventoryCanvas == null) return;

        Camera currentCamera = Camera.main;

        // Eğer Main Camera etiketine sahip bir kamera yoksa (Örn: oda kamerasına geçildiyse), aktif kamerayı bul
        if (currentCamera == null && Camera.allCamerasCount > 0)
        {
            currentCamera = Camera.allCameras[0];
        }

        if (currentCamera == null) return;

        // Eğer mevcut kamera hariç tutulanlardan biriyse, canvas'ı görünmez yap
        if (haricTutulanKameralar.Contains(currentCamera))
        {
            inventoryCanvas.enabled = false;
        }
        else
        {
            inventoryCanvas.enabled = true;
            if (inventoryCanvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                inventoryCanvas.worldCamera = currentCamera;
                
                // Canvas'ın kameranın tam önünde düzgün gözükmesi için
                inventoryCanvas.planeDistance = currentCamera.nearClipPlane + 0.5f; 
            }
        }
    }

    // --- EŞYA YÖNETİMİ ---

    public bool AddItem(string itemName, Sprite icon = null)
    {
        if (mevcutEsyalar.Count >= slotCount)
        {
            Debug.Log("Envanter Dolu!");
            return false;
        }

        // Eşyayı listeye ekle
        InventoryItem yeniEsya = new InventoryItem { itemName = itemName, itemIcon = icon };
        mevcutEsyalar.Add(yeniEsya);

        GorselleriGuncelle();
        return true;
    }

    public void RemoveItem(string itemName)
    {
        InventoryItem silinecekEsya = mevcutEsyalar.Find(e => e.itemName == itemName);
        if (silinecekEsya != null)
        {
            mevcutEsyalar.Remove(silinecekEsya);
            GorselleriGuncelle();
        }
    }

    public bool HasItem(string itemName)
    {
        return mevcutEsyalar.Exists(e => e.itemName == itemName);
    }

    private void GorselleriGuncelle()
    {
        // Tüm slotları temizle
        foreach (var img in slotImages)
        {
            img.sprite = null;
            img.enabled = false;
        }

        // Sahip olunan eşyaları slotlara yerleştir
        for (int i = 0; i < mevcutEsyalar.Count; i++)
        {
            if (i < slotImages.Count)
            {
                if (mevcutEsyalar[i].itemIcon != null)
                {
                    slotImages[i].sprite = mevcutEsyalar[i].itemIcon;
                    slotImages[i].enabled = true;
                }
            }
        }
    }
}
