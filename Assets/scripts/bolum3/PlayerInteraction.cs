using UnityEngine;
using UnityEngine.Events;

/*
KULLANIM REHBERİ:
1. Etkileşime girilecek tüm nesnelere (Kapı, meşale, sandık vs.) bu scripti ekleyin.2. "Etkileşim Mesafesi"ni ayarlayın. Oyuncu bu mesafeden uzaksa tıklama çalışmaz.3. F tuşuna basılarak veya Tıklanarak etkileşime girilebilir.4. "Fare Üzerine Gelince Görsel" kısımlarını ayarlayarak (opsiyonel) hover efektleri verebilirsiniz.5. "EtkilesimeGirilince" eventine (Unity Inspector üzerinden + ikonuna basarak) çalışmasını istediğiniz diğer scriptlerin fonksiyonlarını bağlayın (Örn: LevelManager.KapiyiAcmayiDene).*/
public class PlayerInteraction : MonoBehaviour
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

    private bool oyuncuYakinMi = false;
    private bool fareUzerinde = false;

    private void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && normalGorsel == null) normalGorsel = spriteRenderer.sprite;
    }

    private void Update()
    {
        if (oyuncuTransform == null)
        {
            Debug.LogWarning(gameObject.name + ": PlayerInteraction scriptinde Oyuncu Transform boş! Lütfen Inspector'dan karakteri sürükleyin.");
            return;
        }

        // Mesafeyi kontrol et
        oyuncuYakinMi = Vector2.Distance(transform.position, oyuncuTransform.position) <= etkilesimMesafesi;

        // F tuşuna basılırsa (ve yakındaysa) etkileşime gir
        if (Input.GetKeyDown(KeyCode.F) && oyuncuYakinMi && fareUzerinde)
        {
            EtkilesimTetikle();
        }
    }

    private void OnMouseEnter()
    {
        fareUzerinde = true;
        if (spriteRenderer != null && uzerineGelininceGorsel != null)
        {
            spriteRenderer.sprite = uzerineGelininceGorsel;
        }
    }

    private void OnMouseExit()
    {
        fareUzerinde = false;
        if (spriteRenderer != null && normalGorsel != null)
        {
            spriteRenderer.sprite = normalGorsel;
        }
    }

    private void OnMouseDown()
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
        // Tanımlanan tüm işlemleri (UnityEvent) tetikler.
        EtkilesimeGirilince?.Invoke();
    }
}
