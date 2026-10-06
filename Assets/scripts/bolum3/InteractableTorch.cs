using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/*
KULLANIM REHBERİ:
1. Meşale objelerinize bu scripti atayın.
2. "sonukGorsel" ve "yanikGorsel" kısımlarına ilgili resimleri sürükleyin.
3. Objenizde mutlaka tıklamayı algılaması için bir Collider2D olmalıdır (Örn: BoxCollider2D).
4. Meşale tıklandığında durumunu değiştirir, görselini değiştirir ve TorchPuzzleManager'a haber verir.
*/
public class InteractableTorch : MonoBehaviour, IPointerClickHandler
{
    [Header("Görseller")]
    public Sprite sonukGorsel;
    public Sprite yanikGorsel;

    [Header("Durum")]
    public bool yaniyorMu = false;

    [Tooltip("Bu meşalenin şifredeki sırası veya numarası")]
    public int mesaleID;

    private SpriteRenderer spriteRenderer;
    private Image uiImage;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        uiImage = GetComponent<Image>();
        GorseliGuncelle();
    }

    // 2D Dünyadaki objeler (Collider'a tıklanırsa) için
    private void OnMouseDown()
    {
        Tetikle();
    }

    // Canvas (Arayüz) objeleri için (Image'e tıklanırsa)
    public void OnPointerClick(PointerEventData eventData)
    {
        Tetikle();
    }

    private void Tetikle()
    {
        // Tıklanınca durumunu tersine çevir
        yaniyorMu = !yaniyorMu;
        GorseliGuncelle();

        // Puzzle manager'a değişiklik olduğunu bildir
        if (TorchPuzzleManager.Instance != null)
        {
            TorchPuzzleManager.Instance.MesaleDurumuDegisti(mesaleID, yaniyorMu);
        }
    }

    private void GorseliGuncelle()
    {
        // 2D obje ise SpriteRenderer kullan
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = yaniyorMu ? yanikGorsel : sonukGorsel;
        }
        // Arayüz objesi ise Image kullan
        else if (uiImage != null)
        {
            uiImage.sprite = yaniyorMu ? yanikGorsel : sonukGorsel;
        }
    }
}
