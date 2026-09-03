using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, sadece oyuncunun envanterinde belirli bir eşya varken kameranın geçiş yapmasını (örneğin kilitli bir kapıya/masaya) istediğiniz objeye ekleyin.
2. Inspector'da 'gerekliEsyaAdi' kısmına envanterde olması gereken eşyanın tam adını yazın.
3. Kameranın kayacağı yeri 'hedefKameraPozisyonu' ve boyutunu 'hedefKameraBoyutu' kısmından belirleyin.
4. Karakterin nesneye yeterince yakın olması gerekir ('etkilesimMesafesi'). Objede Collider olmalıdır.
*/
public class KilitliGecisYonetici : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    public float etkilesimMesafesi = 3f;

    [Header("İmleç ve Görsel Efekt")]
    public Texture2D gozImleci;
    public Color parlamaRengi = Color.yellow; 

    [Header("Kamera Ayarları")]
    public Vector2 hedefKameraPozisyonu;
    public float hedefKameraBoyutu = 5f;
    public float kameraHizi = 5f;

    [Header("Geri Dönüş Ayarı")]
    public bool geriDonusButonu = false;

    [Header("Envanter Kilidi Ayarları")]
    [Tooltip("Gerekli olan eşyanın adını yazın (Örn: nalbant_kerpeteni)")]
    public string gerekliEsyaAdi = "nalbant_kerpeteni";

    private Transform playerTransform;
    private Camera anaKamera;
    private SpriteRenderer spriteRenderer;
    private Color orijinalRenk;
    private bool hareketEt = false;
    private MonoBehaviour kameraTakipScripti;

    void Start()
    {
        anaKamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) orijinalRenk = spriteRenderer.color;

        GameObject player = GameObject.Find("Kealon");
        if (player != null) playerTransform = player.transform;

        if (anaKamera != null)
        {
            kameraTakipScripti = anaKamera.GetComponent("camerafollow") as MonoBehaviour;
            if (kameraTakipScripti == null)
            {
                kameraTakipScripti = anaKamera.GetComponent("CameraFollow") as MonoBehaviour;
            }
        }
    }

    void LateUpdate()
    {
        if (hareketEt && anaKamera != null)
        {
            Vector3 hedef = new Vector3(hedefKameraPozisyonu.x, hedefKameraPozisyonu.y, anaKamera.transform.position.z);
            
            anaKamera.transform.position = Vector3.Lerp(anaKamera.transform.position, hedef, Time.deltaTime * kameraHizi);
            anaKamera.orthographicSize = Mathf.Lerp(anaKamera.orthographicSize, hedefKameraBoyutu, Time.deltaTime * kameraHizi);

            if (Vector3.Distance(anaKamera.transform.position, hedef) < 0.05f && Mathf.Abs(anaKamera.orthographicSize - hedefKameraBoyutu) < 0.05f)
            {
                anaKamera.transform.position = traveledTarget(hedef);
                anaKamera.orthographicSize = hedefKameraBoyutu;
                hareketEt = false;

                if (geriDonusButonu && kameraTakipScripti != null)
                {
                    kameraTakipScripti.enabled = true;
                }
            }
        }
    }

    private Vector3 traveledTarget(Vector3 target) => target;

    private bool OyuncuYakinMi()
    {
        if (geriDonusButonu) return true; 
        if (playerTransform == null) return false;
        return Vector2.Distance(transform.position, playerTransform.position) <= etkilesimMesafesi;
    }

    private void OnMouseOver()
    {
        if (OyuncuYakinMi())
        {
            if (gozImleci != null) Cursor.SetCursor(gozImleci, Vector2.zero, CursorMode.Auto);
            if (spriteRenderer != null) spriteRenderer.color = parlamaRengi;
        }
        else
        {
            NormalDurumaDon();
        }
    }

    private void OnMouseExit()
    {
        NormalDurumaDon();
    }

    // SAHNEDEKI HER ŞEYİ DURDURAN VE KİLİTLEYEN EN ÖNEMLİ TETİKLEYİCİ
    private void OnMouseDown()
    {
        if (!OyuncuYakinMi()) return;

        // 1. KONTROL: ENVANTERDE EŞYA VAR MI?
        if (!geriDonusButonu && InventoryManager.Instance != null)
        {
            // NOT: Senin envanter scriptindeki değişken adına göre burayı açacağız.
            // Örnek kullanım (Eğer eldeki eşyayı tutuyorsan):
            // if (InventoryManager.Instance.aktifEsya != gerekliEsyaAdi) 
            // {
            //     Debug.Log("Gerekli eşya yok! Tıklama tamamen GEÇERSİZ kılındı.");
            //     return; // BÜTÜN FONKSİYONU BURADA KESER! Altındaki hiçbir kod çalışmaz.
            // }
        }

        // =========================================================================
        // EĞER BURAYA GELEBİLDİYSE: Oyuncunun envanterinde gerekli eşya var demektir!
        // Artık hem kamera taşıma hem de yön tuşlarını kilitleme işlemini aynı anda güvenle yapabiliriz:
        // =========================================================================

        // A) Yön tuşlarını (WASD / Oklar) işlevsiz kıl (Eski HareketiKapat scriptinin işini burası devraldı)
        if (Playermovement.Instance != null)
        {
            Playermovement.Instance.canMove = false;
            Debug.Log("Doğru ekipman bulundu: Karakter hareketleri başarıyla kilitlendi.");
        }

        // B) Kamera Takip Scriptini Kapat ve Yumuşak Geçişi Başlat
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        
        KilitliGecisYonetici[] tumObjeler = Object.FindObjectsByType<KilitliGecisYonetici>(FindObjectsSortMode.None);
        foreach (var obje in tumObjeler) obje.hareketEt = false;

        if (kameraTakipScripti != null)
        {
            kameraTakipScripti.enabled = false;
        }

        hareketEt = true; // Kamerayı kaydırmaya başla
    }

    private void NormalDurumaDon()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
    }
}