using UnityEngine;
using UnityEngine.UI;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti görseli değişecek olan 2D Sprite nesnesine veya UI Image nesnesine ekleyin.
2. Unity Inspector'da 'yeniGorsel' kısmına dönüşmesini istediğiniz resmi sürükleyin.
3. Eğer scripti bir SpriteRenderer veya Image bileşeni olan objeye eklediyseniz otomatik bulur, aksi halde ilgili kısımlara manuel atama yapabilirsiniz.
4. Nesnenin tıklanarak değişmesi için üzerinde Collider olmalıdır, ya da UI butonundan 'GorseliDegistir' fonksiyonunu çağırabilirsiniz.
*/
public class GorselDegistirici : MonoBehaviour
{
    [Header("Yeni Görsel Ayarları")]
    [Tooltip("Tıklandığında dönüşmesini istediğin yeni resim/sprite")]
    public Sprite yeniGorsel;

    [Header("Bileşen Referansları (İsteğe Bağlı)")]
    [Tooltip("Boş bırakırsan nesnedeki SpriteRenderer veya Image bileşeni otomatik bulunur.")]
    public SpriteRenderer sahnedeSpriteRenderer;
    public Image uiImage;

    private void Start()
    {
        // Sahnede 2D nesne ise SpriteRenderer'ı bul
        if (sahnedeSpriteRenderer == null)
            sahnedeSpriteRenderer = GetComponent<SpriteRenderer>();

        // UI Elemanı ise Image bileşenini bul
        if (uiImage == null)
            uiImage = GetComponent<Image>();
    }

    // Hem sahnede 2D Collider'lı nesnelere tıklandığında çalışır
    private void OnMouseDown()
    {
        GorseliDegistir();
    }

    // Hem de UI Butonlarının OnClick olayından çağrılabilir
    public void GorseliDegistir()
    {
        if (yeniGorsel == null)
        {
            Debug.LogWarning(gameObject.name + " üzerindeki GorselDegistirici scriptinde 'yeniGorsel' atanmamış!");
            return;
        }

        // 1. Sahne üzerindeki 2D Sprite ise
        if (sahnedeSpriteRenderer != null)
        {
            sahnedeSpriteRenderer.sprite = yeniGorsel;
        }

        // 2. UI üzerindeki Image ise
        if (uiImage != null)
        {
            uiImage.sprite = yeniGorsel;
        }
    }
}