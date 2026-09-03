using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, tıklandığında sahnedeki başka bir kameraya geçiş yapmasını (örneğin bir bulmacaya veya masaya yakınlaşmayı) istediğiniz objeye ekleyin.
2. Inspector'da 'aktifEdilecekKamera' kısmına, tıklandığında açılacak kamerayı sürükleyin.
3. 'etkilesimMesafesi' ile karakterin nesneye ne kadar yaklaşması gerektiğini ayarlayın.
4. Eğer tıklama için belirli eşyalar gerekiyorsa aynı objeye 'ItemKontrol' scripti de ekleyebilirsiniz.
*/
public class ItemTiklama : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    public float etkilesimMesafesi = 3f;

    [Header("İmleç ve Görsel Efekt")]
    public Texture2D gozImleci;
    public Color parlamaRengi = Color.yellow; 

    [Header("Yeni Kamera Sistemi")]
    [Tooltip("Bu nesneye tıklandığında aktif edilecek olan kamerayı sürükleyin.")]
    public GameObject aktifEdilecekKamera;

    private Transform playerTransform;
    private SpriteRenderer spriteRenderer;
    private Color orijinalRenk;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) orijinalRenk = spriteRenderer.color;

        GameObject player = GameObject.Find("Kealon");
        if (player != null) playerTransform = player.transform;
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
            // EĞER bu objede bir "ItemKontrol" scripti varsa önce malzemeleri sorgula!
            ItemKontrol gereksinimKontrolu = GetComponent<ItemKontrol>();
            if (gereksinimKontrolu != null)
            {
                if (!gereksinimKontrolu.KosullarSaglandiMi())
                {
                    // Malzemeler eksikse uyarımızı veriyoruz
                    gereksinimKontrolu.EngellemeUyarisiVer();

                    // Karakterin takılı kalmasını önlemek için hareket kilidini açıyoruz
                    KarakterHareketiniGeriAc();
                    return; 
                }
            }

            // Koşullar sağlandıysa normal geçişe devam et:
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            KamerayiDegistir();
        }
    }

    private void KarakterHareketiniGeriAc()
    {
        // Playermovement instance kontrolü yaparak karakterin hareketini geri açıyoruz
        if (Playermovement.Instance != null)
        {
            Playermovement.Instance.canMove = true;
            Debug.Log("Malzemeler eksik: Karakterin hareketi kilitlenmeden geri açıldı.");
        }
    }

    private void KamerayiDegistir()
    {
        if (aktifEdilecekKamera != null)
        {
            PasiflestirDigerKameralari();
            aktifEdilecekKamera.SetActive(true);
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} üzerindeki ItemTiklama scriptinde aktif edilecek kamera seçilmemiş!");
        }
    }

    private void PasiflestirDigerKameralari()
    {
        Camera[] tumKameralar = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera kam in tumKameralar)
        {
            if (kam.gameObject != aktifEdilecekKamera)
            {
                kam.gameObject.SetActive(false);
            }
        }
    }

    private void NormalDurumaDon()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
    }
}