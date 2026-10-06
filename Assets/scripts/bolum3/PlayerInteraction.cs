using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI; // UI(Canvas) içindeki Image objeleri için gerekli

public class PlayerInteraction : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("--- 1. TEMEL AYARLAR ---")]
    public float etkilesimMesafesi = 3f;
    public Transform oyuncuTransform;
    [Tooltip("Etkileşim başarılı olduğunda çalışacak ekstra olaylar (Kapı açılması, ses çalması vb.)")]
    public UnityEvent EtkilesimeGirilince;

    [Header("--- 2. GÖRSEL / İMLEÇ AYARLARI ---")]
    [Tooltip("Sahnede ise SpriteRenderer, Arayüzde (Canvas'ta) ise Image objesini sürükleyin.")]
    public SpriteRenderer spriteRenderer;
    public Image uiImage; // UI nesneleri için
    public Texture2D uzerineGelininceImlec;
    [Tooltip("Fare üzerine gelince objenin alacağı parlama rengi")]
    public Color uzerineGelininceRenk = new Color(1f, 1f, 0.6f); // Varsayılan olarak açık sarı parlama
    private Color orijinalRenk = Color.white;

    [Header("--- 3. EŞYA YERLEŞTİRME VE TOPLAMA ---")]

    [Header("Yerleştirme (Kullanma) Ayarları")]
    [Tooltip("Bu objeyle etkileşime girmek için oyuncunun envanterinde olması gereken eşyanın resmi (Boş bırakılırsa eşya istemez)")]
    public Sprite istenenEsyaGorseli;
    [Tooltip("Eşya kullanıldığında envanterden silinsin mi?")]
    public bool kullanilincaSilinsin = true;

    [Header("Toplama Ayarları")]
    [Tooltip("Etkileşim başarılı olduğunda oyuncuya verilecek eşyanın resmi (Boş bırakılırsa eşya vermez)")]
    public Sprite toplanacakEsyaIkonu;
    [Tooltip("Envantere kaç adet eklenecek?")]
    public int verilecekEsyaMiktari = 1;

    [Header("Görsel Değişim")]
    [Tooltip("İşlemden sonra objenin bürüneceği yeni resim (Doğrudan Sprite sürükleyebilirsiniz)")]
    public Sprite islemSonrasiGorsel;
    [Tooltip("Veya içinde SpriteRenderer/Image olan bir obje de sürükleyebilirsiniz (Üstteki boşsa buna bakar)")]
    public GameObject islemSonrasiObje;

    // Durumlar
    private bool islemTamamlandiMi = false;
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
            TiklamaAlgilandi();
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

        // İşlem henüz tamamlanmadıysa (hala etkileşime girilebiliyorsa) parlat
        if (!islemTamamlandiMi)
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

        // Dışarı çıkınca orijinal renge döndür (işlem tamamlanmadıysa)
        if (!islemTamamlandiMi)
        {
            if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
            else if (uiImage != null) uiImage.color = orijinalRenk;
        }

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
        // Tıklanınca imleci düzelt
        if (uzerineGelininceImlec != null)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        // Eğer daha önceden yerleştirme/toplama yapıldıysa tekrar çalışma
        if (islemTamamlandiMi) return;

        // 1. EŞYA İSTEME (YERLEŞTİRME) KONTROLÜ
        if (istenenEsyaGorseli != null)
        {
            string arananEsyaAdi = istenenEsyaGorseli.name;

            if (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(arananEsyaAdi))
            {
                // Oyuncuda eşya var, yerleştir!
                if (kullanilincaSilinsin)
                {
                    InventoryManager.Instance.EsyaSil(arananEsyaAdi);
                }
                Debug.Log($"{arananEsyaAdi} başarıyla kullanıldı/yerleştirildi.");
            }
            else
            {
                // Oyuncuda eşya yok, işlemi iptal et
                Debug.Log($"Bu objeyle etkileşime girmek için '{arananEsyaAdi}' gerekiyor!");
                return; // Alt kısımdaki eşya verme veya event tetikleme çalışmaz!
            }
        }

        // 2. EŞYA TOPLAMA (VERME) KONTROLÜ
        if (toplanacakEsyaIkonu != null && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(toplanacakEsyaIkonu, verilecekEsyaMiktari);
            Debug.Log("Eşya envantere eklendi.");
        }

        // 3. İŞLEMİ TAMAMLA VE GÖRSELİ DEĞİŞTİR
        IslemiTamamla();
    }

    private void IslemiTamamla()
    {
        // Eğer bu obje bizden eşya istiyorsa veya bize eşya veriyorsa, bir daha tetiklenmemesi için kilitliyoruz.
        if (istenenEsyaGorseli != null || toplanacakEsyaIkonu != null)
        {
            islemTamamlandiMi = true;
        }

        // 1. Tanımlanan diğer tüm işlemleri (UnityEvent) tetikle (Örn: Kapı açılması)
        // (Objeyi yok etmeden önce eventleri çalıştırıyoruz ki hata vermesin)
        EtkilesimeGirilince?.Invoke();

        // 2. Yeni görseli bul (Önce Sprite'a bak, boşsa Objeden çek)
        Sprite yeniGorsel = islemSonrasiGorsel;
        if (yeniGorsel == null && islemSonrasiObje != null)
        {
            if (islemSonrasiObje.GetComponent<SpriteRenderer>() != null)
                yeniGorsel = islemSonrasiObje.GetComponent<SpriteRenderer>().sprite;
            else if (islemSonrasiObje.GetComponent<Image>() != null)
                yeniGorsel = islemSonrasiObje.GetComponent<Image>().sprite;
        }

        // 3. Görsel Değişimi VEYA Yok Etme
        if (yeniGorsel != null)
        {
            // Yeni bir görsel ayarlandıysa objenin resmini değiştir ve normal rengine döndür
            if (spriteRenderer != null) spriteRenderer.sprite = yeniGorsel;
            else if (uiImage != null) uiImage.sprite = yeniGorsel;

            if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
            else if (uiImage != null) uiImage.color = orijinalRenk;
        }
        else if (toplanacakEsyaIkonu != null)
        {
            // Yeni bir resim verilmemişse VE bu bir "Toplama" işlemine aitse (yerden taş almak gibi)
            // Alındı hissini vermek için objeyi tamamen gizle (sahneden silme)
            gameObject.SetActive(false);
        }
        else
        {
            // Sadece etkileşim işlemiyse parlamayı iptal edip eski renge dön
            if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
            else if (uiImage != null) uiImage.color = orijinalRenk;
        }
    }
}
