using UnityEngine;

public class OltaHareketiAc : MonoBehaviour
{
    // Bu fonksiyonu istersen bir Butonun OnClick() olayına bağlayabilirsin,
    // istersen de kendi tetikleyici scriptlerinin içinden çağırabilirsin.
    public void OltaKontrolunuAc()
    {
        OltaMiniGame oltaSistemi = FindObjectOfType<OltaMiniGame>();
        if (oltaSistemi != null)
        {
            oltaSistemi.OyunHareketiniAc();
        }
        else
        {
            Debug.LogError("Sahnede OltaMiniGame scripti bulunamadı!");
        }
    }

    // Eğer bir alana tıklandığında (Collider varsa) açılmasını istersen:
    private void OnMouseDown()
    {
        OltaKontrolunuAc();
    }
}