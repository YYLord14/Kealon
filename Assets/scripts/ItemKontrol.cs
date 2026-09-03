using UnityEngine;
using System.Collections;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, bir objeyle etkileşime girmeden önce envanterde belirli eşyaların olmasını şart koşmak istediğiniz nesnelere ekleyin.
2. Inspector'da 'gerekenItemlar' listesine envanterde olması gereken eşyaların isimlerini yazın.
3. 'eksikMalzemePaneli' kısmına, eşya yoksa ekranda 3 saniye görünüp kaybolacak olan uyarı UI (Canvas/Panel) objesini sürükleyin.
4. Genellikle 'ItemTiklama' gibi diğer scriptlerle birlikte çalışır.
*/
public class ItemKontrol : MonoBehaviour
{
    [Header("Gereken Malzemeler")]
    [Tooltip("Bu etkileşimin gerçekleşmesi için envanterde olması gereken itemların tam isimleri (Örn: gomlek, sapka, cubuk)")]
    public string[] gerekenItemlar;

    [Header("Görsel Geri Bildirim Nesnesi")]
    [Tooltip("Malzemeler eksik olduğunda 3 saniyeliğine görünüp kaybolacak olan nesneyi buraya sürükleyin.")]
    public GameObject eksikMalzemePaneli;

    private Coroutine aktifGosterimSureci;

    public bool KosullarSaglandiMi()
    {
        if (gerekenItemlar == null || gerekenItemlar.Length == 0)
        {
            return true;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("Sahnede InventoryManager.Instance bulunamadı!");
            return false;
        }

        foreach (string itemAdi in gerekenItemlar)
        {
            if (!InventoryManager.Instance.HasItem(itemAdi))
            {
                return false; 
            }
        }

        return true;
    }

    public void EngellemeUyarisiVer()
    {
        if (eksikMalzemePaneli != null)
        {
            if (aktifGosterimSureci != null)
            {
                StopCoroutine(aktifGosterimSureci);
            }

            aktifGosterimSureci = StartCoroutine(GeriBildirimGoster());
        }
        else
        {
            Debug.LogWarning(gameObject.name + " üzerindeki ItemKontrol scriptinde 'Eksik Malzeme Paneli' seçilmemiş!");
        }
    }

    private IEnumerator GeriBildirimGoster()
    {
        eksikMalzemePaneli.SetActive(true);

        yield return new WaitForSeconds(3f);

        eksikMalzemePaneli.SetActive(false);

        aktifGosterimSureci = null;
    }
}