using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti konuşacak olan NPC'ye veya nesneye ekleyin.
2. Inspector'da 'konusmaBalonlari' listesine sırasıyla gösterilecek konuşma balonlarını (Canvas/Panel/UI) sürükleyin.
3. 'baloncukSuresi' kısmından her bir konuşmanın ekranda ne kadar kalacağını belirleyin.
4. 'etkilesimMesafesi' ile karakterin NPC'ye ne kadar yaklaşması gerektiğini ayarlayın.
*/
public class NPCDialogSistemi : MonoBehaviour
{
    [Header("Mesafe Kontrolü")]
    public float etkilesimMesafesi = 3f;

    [Header("İmleç ve Görsel Efekt")]
    public Texture2D gozImleci;
    public Color parlamaRengi = Color.yellow;

    [Header("Konuşma Balonları Ayarları")]
    [Tooltip("Her baloncuk için konuşma süresi (Saniye)")]
    public float baloncukSuresi = 3f;
    
    [Tooltip("Konuşma balonlarının görsellerini sırasıyla buraya ekleyin (Maksimum 5 adet)")]
    public List<GameObject> konusmaBalonlari = new List<GameObject>();

    private Transform playerTransform;
    private SpriteRenderer spriteRenderer;
    private Color orijinalRenk;
    private bool konusuyorMu = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) orijinalRenk = spriteRenderer.color;

        GameObject player = GameObject.Find("Kealon");
        if (player != null) playerTransform = player.transform;

        BalonlarinHepsiniGizle();
    }

    private bool OyuncuYakinMi()
    {
        if (playerTransform == null) return false;
        return Vector2.Distance(transform.position, playerTransform.position) <= etkilesimMesafesi;
    }

    private void OnMouseOver()
    {
        if (konusuyorMu) return;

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
        if (!konusuyorMu)
        {
            NormalDurumaDon();
        }
    }

    private void OnMouseDown()
    {
        if (OyuncuYakinMi() && !konusuyorMu)
        {
            NormalDurumaDon(); 
            StartCoroutine(KonusmaDongusu());
        }
    }

    IEnumerator KonusmaDongusu()
    {
        konusuyorMu = true;

        for (int i = 0; i < konusmaBalonlari.Count; i++)
        {
            if (konusmaBalonlari[i] != null)
            {
                BalonlarinHepsiniGizle();
                konusmaBalonlari[i].SetActive(true);
                yield return new WaitForSeconds(baloncukSuresi);
            }
        }

        BalonlarinHepsiniGizle();
        konusuyorMu = false;
        Debug.Log("Konuşma bitti, sistem sıfırlandı.");
    }

    private void BalonlarinHepsiniGizle()
    {
        foreach (var balon in konusmaBalonlari)
        {
            if (balon != null) balon.SetActive(false);
        }
    }

    private void NormalDurumaDon()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (spriteRenderer != null) spriteRenderer.color = orijinalRenk;
    }
}