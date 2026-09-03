using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti tıklandığında envanterden bir eşya silmesini istediğiniz oyun objesine (GameObject) ekleyin.
2. Unity Inspector üzerinden 'silinecekEsyaAdi' kısmına silinmesini istediğiniz eşyanın tam adını girin.
3. 'mesafeKontroluOlsunMu' seçeneği ile karakterin nesneye yakın olması gerekip gerekmediğini ayarlayın.
4. Objenin tıklanabilmesi için üzerinde mutlaka bir Collider (Örn: BoxCollider2D) olmalıdır.
*/
public class EnvanterdenEsyaSil : MonoBehaviour
{
    [Header("Envanter Silme Ayarları")]
    [Tooltip("Tıklandığında envanterden silinmesini istediğin eşyanın tam adı (Örn: nalbant_kerpeteni)")]
    public string silinecekEsyaAdi = "nalbant_kerpeteni";

    [Header("Mesafe Kontrolü (Opsiyonel)")]
    [Tooltip("Karakterin bu nesneye tıklayıp eşyayı sildirebilmesi için yakın olması gerekir mi?")]
    public bool mesafeKontroluOlsunMu = true;
    public float etkilesimMesafesi = 3f;

    private Transform playerTransform;

    void Start()
    {
        // Haritadaki karakterimizi buluyoruz
        GameObject player = GameObject.Find("Kealon");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void OnMouseDown()
    {
        // 1. KONTROL: Eğer mesafe kontrolü aktifse oyuncunun yakınlığına bakıyoruz
        if (mesafeKontroluOlsunMu && playerTransform != null)
        {
            float mesafe = Vector2.Distance(transform.position, playerTransform.position);
            if (mesafe > etkilesimMesafesi)
            {
                Debug.Log("Karakter nesneye çok uzakta, eşya silme tetiklenmedi.");
                return; // Karakter uzaktaysa kodu burada keser, hiçbir şey yapmaz
            }
        }

        // 2. KONTROL VE SİLME: Karakter yakınsa veya mesafe kontrolü kapalıysa envantere bakar
        if (InventoryManager.Instance != null)
        {
            // Senin InventoryManager içindeki asıl silme fonksiyonunun adını (EsyaSil, RemoveItem vb.) 
            // projedeki orijinal adına göre güncellemen gerekebilir.
            InventoryManager.Instance.EsyaSil(silinecekEsyaAdi);
            
            Debug.Log("Nesneye tıklandı: Envanter kontrol edildi ve eğer varsa '" + silinecekEsyaAdi + "' başarıyla silindi.");
        }
        else
        {
            Debug.LogWarning("Sahnede InventoryManager (Envanter Sistemi) bulunamadı!");
        }
    }
}