using UnityEngine;

public class Dugme : MonoBehaviour
{
    [Header("Düğme Kimliği")]
    [Tooltip("Bu düğmenin benzersiz numarası (Örn: 0, 1, 2... 7)")]
    public int dugmeID;

    [Header("Görsel Ayarlar")]
    public Texture2D tiklamaImleci; // Fare üzerine geldiğinde görünecek imleç
    public Color varsayilanRenk = Color.white;
    public Color uzerineGelmeRengi = Color.yellow;

    private SpriteRenderer spriteRenderer;
    private KilitYonetici yonetici;
    private bool tiklandiMi = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        yonetici = FindObjectOfType<KilitYonetici>();
        if (spriteRenderer != null) spriteRenderer.color = varsayilanRenk;
    }

    private void OnMouseEnter()
    {
        if (tiklandiMi) return;

        if (spriteRenderer != null)
            spriteRenderer.color = uzerineGelmeRengi;

        if (tiklamaImleci != null)
            Cursor.SetCursor(tiklamaImleci, Vector2.zero, CursorMode.Auto);
    }

    private void OnMouseExit()
    {
        if (tiklandiMi) return;

        if (spriteRenderer != null)
            spriteRenderer.color = varsayilanRenk;

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void OnMouseDown()
    {
        if (tiklandiMi || yonetici == null) return;

        // Fare imlecini normale döndür
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        // Yöneticisine haber ver
        yonetici.DugmeyeBasildi(this);
    }

    public void RenkAyarla(Color yeniRenk)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = yeniRenk;
    }

    public void TiklandiIsaretle(bool durum)
    {
        tiklandiMi = durum;
    }

    public void Sifirla()
    {
        tiklandiMi = false;
        RenkAyarla(varsayilanRenk);
    }
}