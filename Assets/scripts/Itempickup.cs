using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti sahneden toplanıp envantere eklenecek nesnelere (örneğin anahtar, not vb.) ekleyin.
2. Inspector'da 'itemIcon' kısmına, nesne envantere girdiğinde görünecek resmi sürükleyin.
3. Karakterin nesneyi alabilmesi için yaklaşması gereken mesafeyi 'toplamaMesafesi'nden ayarlayın.
4. Nesne tıklandığında envantere eklenir ve sahneden silinir.
*/
public class ItemPickup : MonoBehaviour
{
    [Header("Envanter Ayarları")]
    public Sprite itemIcon; // Eşya envantere girdiğinde görünecek resim

    [Header("Mesafe Ayarı")]
    [Tooltip("Karakterin bu eşyayı alabilmesi için yaklaşması gereken maksimum mesafe (Metre cinsinden)")]
    public float toplamaMesafesi = 2.5f; 

    [Header("Görsel Efektler (Hover)")]
    public Color parlamaRengi = new Color(1f, 1f, 0.6f); // Yakındayken üzerine gelince alacağı renk
    public Texture2D elImleci; // Projedeki "imleç 1" görseli

    private SpriteRenderer spriteRenderer;
    private Color orijinalRenk;
    private Transform playerTransform; // Kealon'un pozisyonunu hafızada tutacağız

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            orijinalRenk = spriteRenderer.color;
        }

        // Sahnede adı "Kealon" olan objeyi otomatik bulup konumunu (transform) alıyoruz
        GameObject player = GameObject.Find("Kealon");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("Sahnede 'Kealon' isimli karakter objesi bulunamadı! Mesafe kontrolü çalışmayabilir.");
        }
    }

    // Karakterin eşyaya yakın olup olmadığını hesaplayan yardımcı fonksiyon
    private bool KarakterYakinMi()
    {
        if (playerTransform == null) return false;

        // Eşya ile Kealon arasındaki gerçek mesafeyi ölçer
        float anlikMesafe = Vector2.Distance(transform.position, playerTransform.position);
        
        // Eğer mesafe belirlediğimiz sınırdan küçük veya eşitse 'true' (yakın) döner
        return anlikMesafe <= toplamaMesafesi;
    }

    // FARE OBJENİN ÜZERİNDEYKEN (Her kare kontrol eder)
    private void OnMouseOver()
    {
        // Eğer karakter yeterince YAKINSA efektleri aktif et
        if (KarakterYakinMi())
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = parlamaRengi;
            }

            if (elImleci != null)
            {
                Cursor.SetCursor(elImleci, Vector2.zero, CursorMode.Auto);
            }
        }
        // Eğer fare üzerindeyken karakter UZAKTAKSA veya uzaklaştıysa efektleri kapat
        else
        {
            NormaleDondu();
        }
    }

    // FARE OBJENİN ÜZERİNDEN TAMAMEN ÇIKTIĞINDA
    private void OnMouseExit()
    {
        NormaleDondu();
    }

    // OBJEYE TIKLANDIĞINDA
    private void OnMouseDown()
    {
        // Tıklandığında da mesafe kontrolü yapıyoruz (Uzaktan tıklarsa toplamasın)
        if (KarakterYakinMi())
        {
            EsyayiTopla();
        }
        else
        {
            Debug.Log("Kealon eşyaya çok uzak! Önce yaklaştırmalısın.");
        }
    }

    // Başka scriptlerden de (örneğin PlayerInteraction) çağrılabilmesi için public yapıldı
    public void EsyayiTopla()
    {
        if (InventoryManager.Instance != null)
        {
            // Envantere ekle
            InventoryManager.Instance.AddItem(itemIcon);

            // İmleci sıfırla ve yerdeki objeyi yok et
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("Sahnede InventoryManager bulunamadı!");
        }
    }

    // Her şeyi eski normal haline döndüren fonksiyon
    private void NormaleDondu()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = orijinalRenk;
        }
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}