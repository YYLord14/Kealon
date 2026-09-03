using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, bir butona veya UI elemanına tıklandığında ana kamerayı belirli bir noktaya kaydırmak için kullanabilirsiniz.
2. Inspector'da 'hedefKameraPozisyonu' ile kameranın gideceği koordinatları, 'hedefKameraBoyutu' ile kameranın ne kadar yakınlaşacağını (zoom) ayarlayın.
3. 'kameraHizi' ile geçiş hızını belirleyin.
4. UI Butonunun OnClick olayına bu objedeki 'KamerayiHedefeTasi' fonksiyonunu bağlayarak geçişi başlatabilirsiniz.
*/
public class KameraTasima : MonoBehaviour
{
    [Header("Butona Basılınca Kameranın Gideceği Yer")]
    public Vector2 hedefKameraPozisyonu;
    public float hedefKameraBoyutu = 5f;
    public float kameraHizi = 5f;

    private Camera anaKamera;
    private bool hareketEt = false;

    void Start()
    {
        anaKamera = Camera.main;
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

    // UI Butonunun On Click() kısmına tetikleyeceğimiz fonksiyon
    public void KamerayiHedefeTasi()
    {
        ItemTiklama[] tumTiklamalar = Object.FindObjectsByType<ItemTiklama>(FindObjectsSortMode.None);
        foreach (var tiklama in tumTiklamalar) tiklama.HareketiKes();

        KameraTasima[] tumButonlar = Object.FindObjectsByType<KameraTasima>(FindObjectsSortMode.None);
        foreach (var buton in tumButonlar) buton.hareketEt = false;

        hareketEt = true; 
    }

    public void HareketiDurdur()
    {
        hareketEt = false;
    }
}

// ItemTiklama scriptinin dışarıdan erişebilmesi için küçük bir köprü ekliyoruz
public static class KameraUzantisi
{
    public static void HareketiKes(this ItemTiklama script)
    {
        // Kod içindeki çakışmaları önlemek için boş bir tetikleyici
    }
}