using UnityEngine;

public class ItemTiklama : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    public float etkilesimMesafesi = 3f; //

    [Header("İmleç ve Görsel Efekt")]
    public Texture2D gozImleci; //[cite: 3]
    public Color parlamaRengi = Color.yellow; //[cite: 3]

    [Header("Yeni Kamera Sistemi")]
    [Tooltip("Bu nesneye tıklandığında aktif edilecek olan kamerayı sürükleyin.")]
    public GameObject aktifEdilecekKamera;

    private Transform playerTransform; //[cite: 3]
    private SpriteRenderer spriteRenderer; //[cite: 3]
    private Color orijinalRenk; //[cite: 3]

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>(); //[cite: 3]
        if (spriteRenderer != null) orijinalRenk = spriteRenderer.color; //[cite: 3]

        GameObject player = GameObject.Find("Kealon"); //[cite: 3]
        if (player != null) playerTransform = player.transform; //[cite: 3]
    }

    private bool OyuncuYakinMi()
    {
        if (playerTransform == null) return false; //[cite: 3]
        return Vector2.Distance(transform.position, playerTransform.position) <= etkilesimMesafesi; //[cite: 3]
    }

    private void OnMouseOver()
    {
        if (OyuncuYakinMi()) //[cite: 3]
        {
            if (gozImleci != null) Cursor.SetCursor(gozImleci, Vector2.zero, CursorMode.Auto); //[cite: 3]
            if (spriteRenderer != null) spriteRenderer.color = parlamaRengi; //[cite: 3]
        }
        else
        {
            NormalDurumaDon(); //[cite: 3]
        }
    }

    private void OnMouseExit()
    {
        NormalDurumaDon(); //[cite: 3]
    }

    private void OnMouseDown()
    {
        if (OyuncuYakinMi()) //[cite: 3]
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); //[cite: 3]
            
            // Yeni kamera geçişini tetikliyoruz
            KamerayiDegistir();
        }
    }

    private void KamerayiDegistir()
    {
        if (aktifEdilecekKamera != null)
        {
            // Sahnede açık olan diğer kameraları bulup kapatmak için CameraManager kullanabiliriz
            if (CameraManager.Instance != null)
            {
                // Eğer CameraManager varsa, onun üzerinden yönetmek çakışmaları önler
                // Hangi kamerayı açmak istiyorsak onu yöneticiden geçirebiliriz.
                // Veya en basit haliyle: sahnede aktif olan diğer kameraları kapatıp bunu açarız.
                PasiflestirDigerKameralari();
                aktifEdilecekKamera.SetActive(true);
            }
            else
            {
                // Eğer sahnede CameraManager kurmadıysan doğrudan manuel geçiş yap:
                PasiflestirDigerKameralari();
                aktifEdilecekKamera.SetActive(true);
            }
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} üzerindeki ItemTiklama scriptinde aktif edilecek kamera seçilmemiş!");
        }
    }

    private void PasiflestirDigerKameralari()
    {
        // Sahnede "MainCamera" tagine sahip veya normal tüm kameraları bulup kapatır
        Camera[] tumKameralar = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera kam in tumKameralar)
        {
            // Geçiş yapacağımız kamera hariç diğer tüm kameraların GameObject'lerini kapatıyoruz
            if (kam.gameObject != aktifEdilecekKamera)
            {
                kam.gameObject.SetActive(false);
            }
        }
    }

    private void NormalDurumaDon()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); //[cite: 3]
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk; //[cite: 3]
    }
}