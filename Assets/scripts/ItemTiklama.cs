using UnityEngine;

public class ItemTiklama : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    public float etkilesimMesafesi = 3f;

    [Header("İmleç ve Görsel Efekt")]
    public Texture2D gozImleci;
    public Color parlamaRengi = Color.yellow; 

    [Header("Kamera Taşıma Ayarları")]
    public Vector2 hedefKameraPozisyonu;
    public float hedefKameraBoyutu = 2f;
    public float kameraHizi = 5f;

    private Transform playerTransform;
    private Camera anaKamera;
    private SpriteRenderer spriteRenderer;
    private Color orijinalRenk;
    private bool hareketEt = false;

    void Start()
    {
        anaKamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) orijinalRenk = spriteRenderer.color;

        GameObject player = GameObject.Find("Kealon");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (hareketEt && anaKamera != null)
        {
            Vector3 hedef = new Vector3(hedefKameraPozisyonu.x, hedefKameraPozisyonu.y, anaKamera.transform.position.z);
            anaKamera.transform.position = Vector3.Lerp(anaKamera.transform.position, hedef, Time.deltaTime * kameraHizi);
            anaKamera.orthographicSize = Mathf.Lerp(anaKamera.orthographicSize, hedefKameraBoyutu, Time.deltaTime * kameraHizi);

            if (Vector3.Distance(anaKamera.transform.position, hedef) < 0.01f && Mathf.Abs(anaKamera.orthographicSize - hedefKameraBoyutu) < 0.01f)
            {
                anaKamera.transform.position = hedef;
                anaKamera.orthographicSize = hedefKameraBoyutu;
                hareketEt = false;
            }
        }
    }

    private bool OyuncuYakinMi()
    {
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
            
            // Sahnede çakışma yaratabilecek tüm diğer hareketleri kapat
            ItemTiklama[] tumTiklamalar = Object.FindObjectsByType<ItemTiklama>(FindObjectsSortMode.None);
            foreach (var tiklama in tumTiklamalar) tiklama.hareketEt = false;

            KameraTasima[] tumButonlar = Object.FindObjectsByType<KameraTasima>(FindObjectsSortMode.None);
            foreach (var buton in tumButonlar) buton.HareketiDurdur();

            hareketEt = true; 
        }
    }

    private void NormalDurumaDon()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
    }
}