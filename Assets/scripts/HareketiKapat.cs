using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, tıklandığında oyuncunun hareketini kilitlemesini istediğiniz nesneye ekleyin.
2. Unity Inspector'da 'etkilesimMesafesi' ile karakterin nesneye ne kadar yaklaşması gerektiğini ayarlayın.
3. Karakterin sahnede "Kealon" adında olması gerekir.
4. Tıklanabilmesi için objenin üzerinde Collider olmalıdır.
*/
public class HareketiKapat : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    [Tooltip("Karakterin yön tuşlarını kapatabilmesi için nesneye ne kadar yakın olması gerektiğini belirler.")]
    public float etkilesimMesafesi = 3f;

    private Transform playerTransform;

    void Start()
    {
        // Sahnede "Kealon" isimli karakterimizi buluyoruz
        GameObject player = GameObject.Find("Kealon");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void OnMouseDown()
    {
        // Eğer karakter sahnede varsa ve belirlenen mesafeden yakınsa çalıştır
        if (playerTransform != null && Vector2.Distance(transform.position, playerTransform.position) <= etkilesimMesafesi)
        {
            if (Playermovement.Instance != null)
            {
                Playermovement.Instance.canMove = false;
                Debug.Log("Karakter yakın: Hareket girdileri (WASD/Oklar) kapatıldı.");
            }
        }
        else
        {
            Debug.Log("Karakter çok uzakta! Hareket kapatma işlemi reddedildi.");
        }
    }
}