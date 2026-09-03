using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, tıklandığında kameranın pürüzsüzce kaymasını istediğiniz bir oyun objesine (2D Sprite) ekleyin.
2. Inspector'da 'hedefKameraPozisyonu' ve 'hedefKameraBoyutu' ayarlarını girin.
3. Bu obje bir çıkış/geri dönüş butonuysa 'geriDonusButonu' seçeneğini işaretleyin (bu sayede tıklandığında mesafe aranmaz ve kamera takibi geri açılır).
4. Objenin tıklanabilmesi için üzerinde mutlaka Collider olmalıdır.
*/
public class KameraTasimaObjesi : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    public float etkilesimMesafesi = 3f;

    [Header("İmleç ve Görsel Efekt")]
    public Texture2D gozImleci;
    public Color parlamaRengi = Color.yellow; 

    [Header("Bu Nesneye Tıklanınca Kameranın Gideceği Yer")]
    public Vector2 hedefKameraPozisyonu;
    public float hedefKameraBoyutu = 5f;
    public float kameraHizi = 5f;

    [Header("Geri Dönüş Ayarı")]
    [Tooltip("Eğer bu nesne geri dönüş (X) butonuysa bunu mutlaka TİKLE!")]
    public bool geriDonusButonu = false;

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

        // Kameradaki orijinal takip kodunu buluyoruz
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
            
            // Kamera hedefe pürüzsüzce kayıyor
            anaKamera.transform.position = Vector3.Lerp(anaKamera.transform.position, hedef, Time.deltaTime * kameraHizi);
            anaKamera.orthographicSize = Mathf.Lerp(anaKamera.orthographicSize, hedefKameraBoyutu, Time.deltaTime * kameraHizi);

            // SENİN FİKRİN: Kamera hedefe tamamen (veya çok çok yakın bir noktaya) oturdu mu?
            if (Vector3.Distance(anaKamera.transform.position, hedef) < 0.05f && Mathf.Abs(anaKamera.orthographicSize - hedefKameraBoyutu) < 0.05f)
            {
                anaKamera.transform.position = hedef;
                anaKamera.orthographicSize = hedefKameraBoyutu;
                hareketEt = false; // Bizim kaydırma hareketimiz bitti.

                // EĞER GERİ DÖNÜŞTEYSEK: Kamera hedefe tam varınca takip modunu tetikliyoruz!
                if (geriDonusButonu && kameraTakipScripti != null)
                {
                    kameraTakipScripti.enabled = true;
                    Debug.Log("Kamera yerine ulaştı, karakter takip modu başarıyla aktif edildi!");
                }
            }
        }
    }

    private bool OyuncuYakinMi()
    {
        // Geri dönüş butonuna tıklarken mesafe aranmasın, ekranın her yerinden basılabilsin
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

    private void OnMouseDown()
    {
        if (OyuncuYakinMi())
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            
            // Sahnede açık kalmış başka taşıma hareketi varsa sıfırla
            KameraTasimaObjesi[] tumObjeler = Object.FindObjectsByType<KameraTasimaObjesi>(FindObjectsSortMode.None);
            foreach (var obje in tumObjeler) obje.hareketEt = false;

            // KRİTİK: Nereye gidiyor olursak olalım, çakışmayı önlemek için takip scriptini ilk tıklandığı an KORUYUCU olarak kapatıyoruz
            if (kameraTakipScripti != null)
            {
                kameraTakipScripti.enabled = false;
            }

            hareketEt = true; // Kayma hareketini başlat
        }
    }

    private void NormalDurumaDon()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
    }
}