using UnityEngine;

public class OltaHareketiKapa : MonoBehaviour
{
    public void OltaKontrolunuKapat()
    {
        OltaMiniGame oltaSistemi = FindObjectOfType<OltaMiniGame>();
        if (oltaSistemi != null)
        {
            oltaSistemi.OyunHareketiniKapat();
        }
        else
        {
            Debug.LogError("Sahnede OltaMiniGame scripti bulunamadı!");
        }
    }

    // Kırmızı Çarpı butonuna tıklandığında otomatik çalışması için:
    private void OnMouseDown()
    {
        OltaKontrolunuKapat();
    }
}