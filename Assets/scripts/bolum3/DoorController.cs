using UnityEngine;

/*
KULLANIM REHBERİ:
1. Kapı objenizin (Örn: Zindan Kapısı) üzerine bu scripti atın.
2. Kapalı (kilitli/bulmaca bitmemiş) görselini ve Açık görselini inspector'dan ayarlayın.
3. Bulmaca bittiğinde bu scriptteki "BulmacaTamamlandi()" fonksiyonunu çağırın. Kapı görseli otomatik değişecektir.
*/
public class DoorController : MonoBehaviour
{
    [Header("Kapı Görselleri")]
    public Sprite kapaliGorsel;
    public Sprite acikGorsel;

    private SpriteRenderer spriteRenderer;
    public bool bulmacaBitti = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GorselGuncelle();
    }

    /// <summary>
    /// Odanın içindeki bulmaca çözüldüğünde bu fonksiyonu çağırın.
    /// </summary>
    public void BulmacaTamamlandi()
    {
        bulmacaBitti = true;
        GorselGuncelle();
    }

    private void GorselGuncelle()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = bulmacaBitti ? acikGorsel : kapaliGorsel;
        }
    }
}
