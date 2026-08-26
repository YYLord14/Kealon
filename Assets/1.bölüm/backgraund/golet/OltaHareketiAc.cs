using UnityEngine;

public class OltaHareketiAc : MonoBehaviour
{
    public void OltaKontrolunuAc()
    {
        // (true) parametresi, sahne ilk açıldığında kapalı olan objeleri de bulmasını sağlar
        OltaMiniGame oltaSistemi = FindFirstObjectByType<OltaMiniGame>(FindObjectsInactive.Include);
        
        if (oltaSistemi != null)
        {
            // Önce mini oyunun ana panelini/nesnesini görünür yapıyoruz
            oltaSistemi.gameObject.SetActive(true);
            
            // Ardından hareket tuşlarını aktif ediyoruz
            oltaSistemi.OyunHareketiniAc();
        }
        else
        {
            Debug.LogError("Sahnede OltaMiniGame scripti bulunamadı!");
        }
    }

    private void OnMouseDown()
    {
        OltaKontrolunuAc();
    }
}