using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems; 
using UnityEngine.UI; // UI(Canvas) içindeki Image objeleri için gerekli

public class PlayerInteraction : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("--- 1. TEMEL AYARLAR ---")]
    public float etkilesimMesafesi = 3f;
    public Transform oyuncuTransform; 
    public UnityEvent EtkilesimeGirilince;

    [Header("--- 2. GÖRSEL / İMLEÇ AYARLARI ---")]
    [Tooltip("Sahnede ise SpriteRenderer, Arayüzde (Canvas'ta) ise Image objesini sürükleyin.")]
    public SpriteRenderer spriteRenderer;
    public Image uiImage; // UI nesneleri için
    public Texture2D uzerineGelininceImlec; 
    [Tooltip("Fare üzerine gelince objenin alacağı parlama rengi")]
    public Color uzerineGelininceRenk = new Color(1f, 1f, 0.6f); // Varsayılan olarak açık sarı parlama
    private Color orijinalRenk = Color.white;

    [Header("--- 3. EŞYA TOPLAMA (OPSİYONEL) ---")]
    [Tooltip("Bu kutu doluysa, tıklandığında otomatik olarak envantere eklenir.")]
    public Sprite toplanacakEsyaIkonu; 
    [Tooltip("Envantere kaç adet eklenecek?")]
    public int verilecekEsyaMiktari = 1;
    public Sprite toplandiktanSonraGorsel; 
    private bool esyaToplandiMi = false;

    private bool oyuncuYakinMi = false;
    private bool fareUzerinde = false;
    private bool isUIObject = false; // Arayüz objesi mi kontrolü (Ölü bölge düzeltmesi için)

    private void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (uiImage == null) uiImage = GetComponent<Image>(); // Eğer obje Canvas içindeyse otomatik Image alır

        // Orijinal renkleri hafızaya al
        if (spriteRenderer != null) orijinalRenk = spriteRenderer.color;
        else if (uiImage != null) orijinalRenk = uiImage.color;

        // Objenin bir UI (Canvas) objesi olup olmadığını RectTransform üzerinden otomatik anlarız.
        isUIObject = GetComponent<RectTransform>() != null;
    }

    private void Update()
    {
        if (oyuncuTransform == null)
        {
            Debug.LogWarning(gameObject.name + ": PlayerInteraction scriptinde Oyuncu Transform boş! Lütfen Inspector'dan karakteri sürükleyin.");
            return;
        }

        // Mesafeyi kontrol et (Eğer obje Canvas UI objesiyse mesafeyi direkt geçerli say)
        if (isUIObject)
        {
            oyuncuYakinMi = true; 
        }
        else
        {
            oyuncuYakinMi = Vector2.Distance(transform.position, oyuncuTransform.position) <= etkilesimMesafesi;
        }

        // F tuşuna basılırsa (ve yakındaysa) etkileşime gir
        if (Input.GetKeyDown(KeyCode.F) && oyuncuYakinMi && fareUzerinde)
        {
            EtkilesimTetikle();
        }
    }

    // --- 1. FİZİK TABANLI TIKLAMALAR (Sahnedeki 2D/3D Objeler ve Collider'lar için) ---
    private void OnMouseEnter() { FareIceriGirdi(); }
    private void OnMouseExit() { FareDisariCikti(); }
    private void OnMouseDown() { TiklamaAlgilandi(); }

    // --- 2. ARAYÜZ (UI/CANVAS) TABANLI TIKLAMALAR (Image ve Collider olmayan objeler için) ---
    public void OnPointerEnter(PointerEventData eventData) { FareIceriGirdi(); }
    public void OnPointerExit(PointerEventData eventData) { FareDisariCikti(); }
    public void OnPointerClick(PointerEventData eventData) 
    { 
        TiklamaAlgilandi(); 
    }

    // --- ORTAK İŞLEM FONKSİYONLARI ---
    private void FareIceriGirdi()
    {
        fareUzerinde = true;
        if (!esyaToplandiMi)
        {
            // Üzerine gelince rengi parlat
            if (spriteRenderer != null) spriteRenderer.color = uzerineGelininceRenk;
            else if (uiImage != null) uiImage.color = uzerineGelininceRenk;

            // İmleci değiştir
            if (uzerineGelininceImlec != null)
                Cursor.SetCursor(uzerineGelininceImlec, Vector2.zero, CursorMode.Auto);
        }
    }

    private void FareDisariCikti()
    {
        fareUzerinde = false;
        
        // Dışarı çıkınca orijinal renge döndür
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
        else if (uiImage != null) uiImage.color = orijinalRenk;

        if (uzerineGelininceImlec != null)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    private void TiklamaAlgilandi()
    {
        if (oyuncuYakinMi)
        {
            EtkilesimTetikle();
        }
        else
        {
            Debug.Log("Obje çok uzak, daha fazla yaklaşmalısın!");
        }
    }

    private void EtkilesimTetikle()
    {
        if (uzerineGelininceImlec != null)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        // 1. Eğer toplanacak bir eşya atanmışsa otomatik olarak eşyayı topla
        if (toplanacakEsyaIkonu != null && !esyaToplandiMi)
        {
            EsyayiTopla();
        }

        // 2. Tanımlanan diğer tüm işlemleri (UnityEvent) tetikler.
        EtkilesimeGirilince?.Invoke();
    }

    // İstenirse UnityEvent içinden veya dışarıdan manuel de çağrılabilir
    public void EsyayiTopla()
    {
        if (esyaToplandiMi) return; // Zaten toplandıysa tekrar toplamasın

        // Eğer eklenecek eşya varsa
        if (toplanacakEsyaIkonu != null && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(toplanacakEsyaIkonu, verilecekEsyaMiktari);
            esyaToplandiMi = true;

            // Toplandıktan sonra değişecek görsel atanmışsa (boş bırakılmamışsa)
            if (toplandiktanSonraGorsel != null)
            {
                if (spriteRenderer != null) spriteRenderer.sprite = toplandiktanSonraGorsel;
                else if (uiImage != null) uiImage.sprite = toplandiktanSonraGorsel;
            }

            // Tıklandıktan ve toplandıktan sonra parlamayı bitir
            if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
            else if (uiImage != null) uiImage.color = orijinalRenk;
        }
        else if (InventoryManager.Instance == null)
        {
            Debug.LogError("Sahnedeki InventoryManager bulunamadı! Eşya envantere eklenemedi.");
        }
    }
}
