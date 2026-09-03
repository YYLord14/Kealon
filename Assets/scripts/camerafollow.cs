using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti oyunun ana kamerasına (Main Camera) ekleyin.
2. Inspector'da 'target' kısmına takip edilecek karakteri (Kealon) sürükleyin.
3. 'minX' ve 'maxX' değerleri ile kameranın gidebileceği sınırları belirleyin.
4. 'smoothSpeed' kameranın takip hızını, 'targetOffsetX' ise kameranın harekete geçmesi için karakterin merkezden ne kadar uzaklaşması gerektiğini belirler.
*/
public class CameraFollow : MonoBehaviour
{
    public Transform target;        // Takip edilecek karakter (Player)
    public float smoothSpeed = 2f;  // Kameranın kayma yumuşaklığı (Yüksek rakam daha hızlı takip eder)
    
    [Header("Sınırlar")]
    public float minX = -15f;       // Kameranın en sol gidebileceği sınır
    public float maxX = 65f;        // Kameranın en sağ gidebileceği sınır (9600 genişliğe göre ayarlanacak)
    public float targetOffsetX = 2f; // Karakter ekranın ne kadar sağına gelince kamera tetiklensin?

    void LateUpdate()
    {
        if (target == null) return;

        // Eğer karakter kameranın merkezinden (targetOffsetX kadar) sağa geçtiyse
        if (target.position.x > transform.position.x + targetOffsetX)
        {
            // Kameranın gitmek istediği yeni X pozisyonunu hesapla
            float targetX = target.position.x - targetOffsetX;

            // Sınırların dışına çıkmasını engelle
            targetX = Mathf.Clamp(targetX, minX, maxX);

            // Mevcut pozisyondan yeni pozisyona yumuşak bir geçiş yap (Lerp)
            float smoothedX = Mathf.Lerp(transform.position.x, targetX, smoothSpeed * Time.deltaTime);
            
            // Kamerayı yeni pozisyona eşitle (Y ve Z değerlerini koruyarak)
            transform.position = new Vector3(smoothedX, transform.position.y, transform.position.z);
        }
        // Eğer geri dönmek isterse ve ekranın soluna yaklaşırsa (İsteğe bağlı)
        else if (target.position.x < transform.position.x - targetOffsetX)
        {
            float targetX = target.position.x + targetOffsetX;
            targetX = Mathf.Clamp(targetX, minX, maxX);
            float smoothedX = Mathf.Lerp(transform.position.x, targetX, smoothSpeed * Time.deltaTime);
            transform.position = new Vector3(smoothedX, transform.position.y, transform.position.z);
        }
    }
}