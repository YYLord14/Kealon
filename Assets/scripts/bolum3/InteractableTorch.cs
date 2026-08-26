using UnityEngine;

/*
KULLANIM REHBERİ:
1. Meşale objelerinize bu scripti atayın.
2. "sonukGorsel" ve "yanikGorsel" kısımlarına ilgili resimleri sürükleyin.
3. Objenizde mutlaka tıklamayı algılaması için bir Collider2D olmalıdır (Örn: BoxCollider2D).
4. Meşale tıklandığında durumunu değiştirir, görselini değiştirir ve TorchPuzzleManager'a haber verir.
*/
public class InteractableTorch : MonoBehaviour
{
    [Header("Görseller")]
    public Sprite sonukGorsel;
    public Sprite yanikGorsel;

    [Header("Durum")]
    public bool yaniyorMu = false;

    [Tooltip("Bu meşalenin şifredeki sırası veya numarası")]
    public int mesaleID;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GorseliGuncelle();
    }

    private void OnMouseDown()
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
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = yaniyorMu ? yanikGorsel : sonukGorsel;
        }
    }
}
