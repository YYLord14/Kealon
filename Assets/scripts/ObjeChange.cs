using UnityEngine;

public class ObjeChange : MonoBehaviour
{
    [Header("Gizlenecek Objeler")]
    [Tooltip("Tıklandığında kapatılacak/gizlenecek objeler")]
    public GameObject[] gizlenecekObjeler;

    [Header("Gösterilecek Objeler")]
    [Tooltip("Tıklandığında açılacak/görünür yapılacak objeler")]
    public GameObject[] gosterilecekObjeler;

    private void OnMouseDown()
    {
        DegisimiYap();
    }

    public void DegisimiYap()
    {
        // 1. Listedeki tüm objeleri gizle
        if (gizlenecekObjeler != null)
        {
            foreach (GameObject obje in gizlenecekObjeler)
            {
                if (obje != null)
                {
                    obje.SetActive(false);
                }
            }
        }

        // 2. Listedeki tüm objeleri göster
        if (gosterilecekObjeler != null)
        {
            foreach (GameObject obje in gosterilecekObjeler)
            {
                if (obje != null)
                {
                    obje.SetActive(true);
                }
            }
        }
    }
}