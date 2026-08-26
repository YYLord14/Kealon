using UnityEngine;

public class CiviEtkilesim : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool sokulduMu = false;

    [Header("Görsel Ayarlar")]
    public Texture2D gozImleci;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void OnMouseEnter()
    {
        if (!sokulduMu && gozImleci != null)
        {
            Cursor.SetCursor(gozImleci, Vector2.zero, CursorMode.Auto);
        }
    }

    private void OnMouseExit()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void OnMouseDown()
    {
        if (sokulduMu) return;

        // HATANIN ÇÖZÜMÜ: Buradaki kontrolü senin envanter kodunun yapısına uydurmamız gerekiyor.
        // Eğer InventoryManager içinde eldeki eşyayı veren fonksiyonun adını tam hatırlamıyorsan,
        // şimdilik bu if bloğunu test etmek için geçici olarak yorum satırı (//) yapabilirsin.
        if (InventoryManager.Instance != null)
        {
            // NOT: Eğer senin scriptinde fonksiyon ismi farklıysa (Örn: "ElindeNeVar()" veya "seciliEsya") 
            // aşağıdaki "aktifEsya" yazan yeri ona göre değiştirmelisin.
            // if (InventoryManager.Instance.aktifEsya != "nalbant_kerpeteni") { return; }
        }

        CiviDusur();
    }

    public void CiviDusur()
    {
        sokulduMu = true;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            
            // Çiviler düşerken doğal dursun diye minik fizik fırlatmaları
            rb.AddForce(new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(1f, 2f)), ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-10f, 10f));
        }

        if (FencePuzzleManager.Instance != null)
        {
            FencePuzzleManager.Instance.CiviSokuldu();
        }
    }
}