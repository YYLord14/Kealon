using UnityEngine;

public class AynaKontrol : MonoBehaviour
{
    public enum SınırlamaTuru { Serbest, SadeceX, SadeceY, Sabit }

    [Header("Eksen Kısıtlaması")]
    public SınırlamaTuru hareketKisitlamasi = SınırlamaTuru.Serbest;

    [Header("Hız ve Dönüş Ayarları")]
    public float hareketHizi = 6f;
    [Tooltip("Sağ/Sol ok tuşuna basılı tutulduğunda saniyelik dönüş hızı (Derece/Saniye)")]
    public float donusHizi = 90f;

    [Header("Seçim Görseli")]
    public Color seciliRenk = Color.yellow;
    public Color normalRenk = Color.white;

    [HideInInspector]
    public bool seciliMi = false;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer != null) 
            normalRenk = spriteRenderer.color;

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        // Başlangıçta tüm aynaları çakılı (itilemez) yapıyoruz
        SecimiKaldir();
    }

    private void OnMouseDown()
    {
        // Sahnede başka bir ayna seçiliyse onun seçimini kaldır
        AynaKontrol[] tumAynalar = FindObjectsByType<AynaKontrol>(FindObjectsSortMode.None);
        foreach (AynaKontrol ayna in tumAynalar)
        {
            ayna.SecimiKaldir();
        }

        Sec();
    }

    private void Update()
    {
        if (!seciliMi) return;

        // Yön Tuşları ile Döndürme
        DonusKontrolu();
    }

    private void FixedUpdate()
    {
        if (!seciliMi || rb == null) return;

        rb.angularVelocity = 0f;

        // WASD ile Fizik Tabanlı Hareket
        HareketKontrolu();
    }

    private void HareketKontrolu()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.D)) h = 1f;
        if (Input.GetKey(KeyCode.A)) h = -1f;
        if (Input.GetKey(KeyCode.W)) v = 1f;
        if (Input.GetKey(KeyCode.S)) v = -1f;

        // Eksen kısıtlamalarına göre girdiyi filtrele
        if (hareketKisitlamasi == SınırlamaTuru.SadeceX) v = 0;
        if (hareketKisitlamasi == SınırlamaTuru.SadeceY) h = 0;
        if (hareketKisitlamasi == SınırlamaTuru.Sabit) { h = 0; v = 0; }

        Vector2 girdiYonu = new Vector2(h, v).normalized;

        rb.velocity = girdiYonu * hareketHizi;
    }

    private void DonusKontrolu()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(0f, 0f, donusHizi * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(0f, 0f, -donusHizi * Time.deltaTime);
        }
    }

    public void Sec()
    {
        seciliMi = true;
        if (spriteRenderer != null) spriteRenderer.color = seciliRenk;

        // Seçilen ayna hareket edebilsin diye Dynamic yapıyoruz
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    public void SecimiKaldir()
    {
        seciliMi = false;
        if (spriteRenderer != null) spriteRenderer.color = normalRenk;

        // Seçilmeyen ayna çakılı kalsın, itilemesin diye Kinematic yapıyoruz
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}