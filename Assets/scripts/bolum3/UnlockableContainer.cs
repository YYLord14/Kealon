using UnityEngine;

/*
KULLANIM REHBERİ:
1. İçerisinden eşya çıkacak olan sandık, kutu vb. objelere bu scripti atayın.
2. "Gerekli Anahtar" kısmına InventoryManager'daki anahtar ismini girin. (Eğer anahtarsızsa boş bırakın).
3. "Icindeki Esya" kısmına, kutu açıldığında envantere girecek eşyanın Sprite'ını atayın.
4. (Opsiyonel) "Acik Gorsel" atarsanız, kutu açıldığında açık haline dönüşür.
5. Objeye tıklanabilmesi için üzerine Collider (Örn: BoxCollider2D) eklemeyi unutmayın.
*/
public class UnlockableContainer : MonoBehaviour
{
    [Header("Kilit Ayarları")]
    public string gerekliAnahtarAdi; // Boş bırakılırsa anahtarsız açılır
    public bool acildiMi = false;

    [Header("İçerik ve Görsel")]
    public Sprite icindekiEsya; // Kutu açıldığında verilecek eşya
    public Sprite acikGorsel; // Kutu açılınca geçilecek sprite

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        if (acildiMi) return; // Zaten açılmışsa bir şey yapma

        // Anahtar kontrolü
        bool anahtarVar = string.IsNullOrEmpty(gerekliAnahtarAdi);

        if (!anahtarVar && InventoryManager.Instance != null)
        {
            anahtarVar = InventoryManager.Instance.HasItem(gerekliAnahtarAdi);
        }

        if (anahtarVar)
        {
            KutuyuAc();
        }
        else
        {
            Debug.Log("Kutuyu açmak için gereken anahtar yok: " + gerekliAnahtarAdi);
            // Buraya kilitli sesi veya sallanma efekti eklenebilir
        }
    }

    private void KutuyuAc()
    {
        acildiMi = true;
        Debug.Log("Kutu Açıldı!");

        // 1. Anahtarı envanterden sil (İsterseniz)
        if (!string.IsNullOrEmpty(gerekliAnahtarAdi) && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EsyaSil(gerekliAnahtarAdi);
        }

        // 2. Görseli değiştir
        if (spriteRenderer != null && acikGorsel != null)
        {
            spriteRenderer.sprite = acikGorsel;
        }

        // 3. İçindeki eşyayı envantere ekle
        if (icindekiEsya != null && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(icindekiEsya);
            Debug.Log(icindekiEsya.name + " envantere eklendi!");
        }
    }
}
