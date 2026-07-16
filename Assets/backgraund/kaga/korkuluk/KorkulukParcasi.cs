using UnityEngine;

public class KorkulukParcasi : MonoBehaviour
{
    [Header("Envanter Ayarı")]
    [Tooltip("Envanterde aranacak ve silinecek olan eşyanın tam görsel adı.")]
    public string esyaAdi;

    [Header("Görsel Değişimi")]
    [Tooltip("Bu parça yerleştirildiğinde aktif edilecek olan RENKLİ/SAĞLAM görsel nesnesi.")]
    public GameObject renkliGorsel;

    private ItemKontrol itemKontrol;
    private Collider2D col;

    void Start()
    {
        itemKontrol = GetComponent<ItemKontrol>();
        col = GetComponent<Collider2D>();

        if (renkliGorsel != null)
        {
            renkliGorsel.SetActive(false);
        }
    }

    private void OnMouseDown()
    {
        if (itemKontrol != null && itemKontrol.KosullarSaglandiMi())
        {
            ParcayiYerlestir();
        }
        else if (itemKontrol != null)
        {
            itemKontrol.EngellemeUyarisiVer();
        }
    }

    private void ParcayiYerlestir()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EsyaSil(esyaAdi);
        }

        if (renkliGorsel != null)
        {
            renkliGorsel.SetActive(true);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = false;
        }

        if (col != null)
        {
            col.enabled = false;
        }

        if (KorkulukKontrol.Instance != null)
        {
            KorkulukKontrol.Instance.ParcaEklendi();
        }
        
        Debug.Log(esyaAdi + " başarıyla korkuluğa yerleştirildi!");
    }
}