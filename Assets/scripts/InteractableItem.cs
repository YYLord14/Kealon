using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, yerden alınabilir eşyalara ekleyin.
2. Unity Inspector'da 'handCursor' kısmına üzerine gelindiğinde çıkacak el ikonunu, 'itemIcon' kısmına ise envanterde görünecek resmi ekleyin.
3. 'interactionDistance' ile karakterin eşyayı alabilmesi için gereken mesafeyi ayarlayın.
4. Objenin üzerinde Collider olmalı ve 'Player' tagine sahip bir karakter sahnede bulunmalıdır.
*/
public class InteractableItem : MonoBehaviour
{
    [Header("Görsel Ayarları")]
    public SpriteRenderer spriteRenderer;
    public Color originalColor = Color.white;
    public Color glowColor = Color.yellow;

    [Header("İmleç ve Envanter")]
    public Texture2D handCursor; // imleç 1 buraya gelecek
    public Sprite itemIcon;     // Envanter slotunda görünecek resim

    [Header("Mesafe Ayarı")]
    public float interactionDistance = 3f; // Oyuncunun ne kadar yakın olması gerektiği

    private Transform playerTransform;
    private bool isPlayerNear = false;
    private bool isMouseOver = false;
    private bool isHandCursorActive = false;

    void Start()
    {
        // Sahnede "Player" tagine sahip objeyi bulur
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Oyuncu ile bu eşya arasındaki mesafeyi ölçüyoruz
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        isPlayerNear = distance <= interactionDistance;

        // SADECE mouse üzerindeyse VE oyuncu yakınsa çalışacak durumlar
        if (isMouseOver && isPlayerNear)
        {
            spriteRenderer.color = glowColor; // Parlama rengi aktif

            if (!isHandCursorActive)
            {
                Cursor.SetCursor(handCursor, Vector2.zero, CursorMode.Auto); // El imleci yap
                isHandCursorActive = true;
            }
        }
        else
        {
            // Oyuncu uzaklaşırsa veya mouse nesneden çekilirse eski haline dön
            spriteRenderer.color = originalColor;

            if (isHandCursorActive)
            {
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); // İmleci normale döndür
                isHandCursorActive = false;
            }
        }
    }

    void OnMouseEnter()
    {
        isMouseOver = true;
    }

    void OnMouseExit()
    {
        isMouseOver = false;
    }

    void OnMouseDown()
    {
        // SADECE el simgesi aktifken (yani hem mouse üstünde hem oyuncu yakınken) tıklanabilir
        if (isPlayerNear && isMouseOver)
        {
            // Envanter yöneticisine ulaşıp bu eşyanın görselini gönderiyoruz
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddItem(itemIcon);
                
                // Obje yok olacağı için imleci hemen normale döndürüyoruz
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                
                // Eşyayı yerden kaldır (sahneden yok et)
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("Sahnede InventoryManager Instance'ı bulunamadı!");
            }
        }
    }
}