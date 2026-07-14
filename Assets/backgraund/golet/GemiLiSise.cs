using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class GemiLiSise : MonoBehaviour
{
    [Header("Görsel Ayarları")]
    public SpriteRenderer spriteRenderer;
    public Color originalColor = Color.white;
    public Color glowColor = Color.yellow;

    [Header("İmleç ve Envanter")]
    public Texture2D handCursor; // İmleç 1
    public Sprite itemIcon;     // Envanter ikonu

    [Header("Mesafe Ayarı")]
    public float interactionDistance = 3f;

    [Header("Durum Kontrolü")]
    [Tooltip("Olta ucu gemiye ulaşana kadar bu kapalı kalacak.")]
    public bool bulmacaCozulduMu = false; 

    private Transform playerTransform;
    private bool isPlayerNear = false;
    private bool isMouseOver = false;
    private bool isHandCursorActive = false;

    void Start()
    {
        // Oyuncuyu bul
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
        // Bulmaca henüz çözülmediyse etkileşime girmesine izin verme
        if (!bulmacaCozulduMu) return;

        if (playerTransform == null) return;

        // Mesafe ölçümü
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        isPlayerNear = distance <= interactionDistance;

        // Mouse üstündeyse ve oyuncu yakınsa parlat ve imleci değiştir
        if (isMouseOver && isPlayerNear)
        {
            spriteRenderer.color = glowColor;

            if (!isHandCursorActive)
            {
                Cursor.SetCursor(handCursor, Vector2.zero, CursorMode.Auto);
                isHandCursorActive = true;
            }
        }
        else
        {
            ResetVisuals();
        }
    }

    void OnMouseEnter()
    {
        if (bulmacaCozulduMu) isMouseOver = true;
    }

    void OnMouseExit()
    {
        isMouseOver = false;
    }

    void OnMouseDown()
    {
        // Sadece bulmaca çözülmüşse, oyuncu yakınsa ve mouse üzerindeyse tıklanabilir
        if (bulmacaCozulduMu && isPlayerNear && isMouseOver)
        {
            if (InventoryManager.Instance != null)
            {
                // Envantere ekle[cite: 2]
                InventoryManager.Instance.AddItem(itemIcon);
                
                // İmleci sıfırla ve objeyi yok et[cite: 2]
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("Sahnede InventoryManager Instance'ı bulunamadı![cite: 2]");
            }
        }
    }

    // Görselleri ve imleci eski haline döndüren yardımcı fonksiyon
    private void ResetVisuals()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (isHandCursorActive)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            isHandCursorActive = false;
        }
    }

    private void OnDisable()
    {
        // Obje bir şekilde devre dışı kalırsa imlecin kilitli kalmasını önleyelim
        ResetVisuals();
    }
}