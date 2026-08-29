using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems; // UI (Canvas) tıklamalarını algılamak için gerekli kütüphane

/*
KULLANIM REHBERİ:
1. Etkileşime girilecek tüm nesnelere (Kapı, meşale, sandık vs.) bu scripti ekleyin.2. "Etkileşim Mesafesi"ni ayarlayın. Oyuncu bu mesafeden uzaksa tıklama çalışmaz.3. F tuşuna basılarak veya Tıklanarak etkileşime girilebilir.4. "Fare Üzerine Gelince Görsel" kısımlarını ayarlayarak (opsiyonel) hover efektleri verebilirsiniz.5. "EtkilesimeGirilince" eventine (Unity Inspector üzerinden + ikonuna basarak) çalışmasını istediğiniz diğer scriptlerin fonksiyonlarını bağlayın (Örn: LevelManager.KapiyiAcmayiDene).*/
public class PlayerInteraction : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Etkileşim Ayarları")]
    public float etkilesimMesafesi = 3f;
    public Transform oyuncuTransform; // Unity Inspector üzerinden karakteri buraya sürükleyin

    [Header("Görsel Ayarları (Opsiyonel)")]
    public SpriteRenderer spriteRenderer;
    public Sprite normalGorsel;
    public Sprite uzerineGelininceGorsel;

    [Header("Tetikte Çalışacak Olay (Event)")]
    public UnityEvent EtkilesimeGirilince;

    [Header("Envanter Ayarları (Opsiyonel)")]
    public string gerekliEsya; // Etkileşime girmek için gereken eşyanın adı (Örn: Anahtar)
    public bool gerekliEsyayiTuket = false; // Etkileşimden sonra bu eşya envanterden silinsin mi?
    public string verilecekEsya; // Etkileşim sonucunda oyuncuya verilecek eşya (Örn: Altın)
    public Sprite verilecekEsyaIkonu; // Verilecek eşyanın envanterde görünecek ikonu

    private bool oyuncuYakinMi = false;
    private bool fareUzerinde = false;
    private bool isUIObject = false; // Arayüz objesi mi kontrolü (Ölü bölge düzeltmesi için)

    private void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && normalGorsel == null) normalGorsel = spriteRenderer.sprite;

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

        // Mesafeyi kontrol et (Eğer obje Canvas UI objesiyse mesafeyi direkt geçerli say - Ölü Bölge Temizliği)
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
    public void OnPointerClick(PointerEventData eventData) { TiklamaAlgilandi(); }


    // --- ORTAK İŞLEM FONKSİYONLARI ---
    private void FareIceriGirdi()
    {
        fareUzerinde = true;
        if (spriteRenderer != null && uzerineGelininceGorsel != null)
        {
            spriteRenderer.sprite = uzerineGelininceGorsel;
        }
    }

    private void FareDisariCikti()
    {
        fareUzerinde = false;
        if (spriteRenderer != null && normalGorsel != null)
        {
            spriteRenderer.sprite = normalGorsel;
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
        // 1. Gerekli eşya kontrolü
        if (!string.IsNullOrEmpty(gerekliEsya) && Bolum3InventoryManager.Instance != null)
        {
            if (!Bolum3InventoryManager.Instance.HasItem(gerekliEsya))
            {
                Debug.Log($"Bu objeyle etkileşime girmek için '{gerekliEsya}' eşyasına ihtiyacın var!");
                return; // Gerekli eşya yoksa etkileşimi iptal et
            }

            // Gerekli eşyayı tüket (kullan)
            if (gerekliEsyayiTuket)
            {
                Bolum3InventoryManager.Instance.RemoveItem(gerekliEsya);
            }
        }

        // 2. Eşya verme işlemi
        if (!string.IsNullOrEmpty(verilecekEsya) && Bolum3InventoryManager.Instance != null)
        {
            bool basarili = Bolum3InventoryManager.Instance.AddItem(verilecekEsya, verilecekEsyaIkonu);
            
            if (!basarili)
            {
                // Eğer envanter doluysa eşyayı alamayacağımız için etkileşimi kesiyoruz.
                Debug.Log("Envanter dolu, eşya alınamadı! Etkileşim tamamlanmadı.");
                return; 
            }
        }

        // 3. Tanımlanan tüm işlemleri (UnityEvent) tetikler.
        EtkilesimeGirilince?.Invoke();
    }
}
