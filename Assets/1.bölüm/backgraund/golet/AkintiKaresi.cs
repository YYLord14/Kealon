using UnityEngine;

public enum ItmeYonu
{
    Yukari,
    Asagi,
    Sol,
    Sag
}

public class AkintiKaresi : MonoBehaviour
{
    [Header("Akıntı Konumu (Matris Koordinatı)")]
    public int satir;
    public int sutun;

    [Header("İtme Yönü ve Mesafesi")]
    public ItmeYonu itmeYonu = ItmeYonu.Sag;
    public int itmeMesafe = 1;

    void Start()
    {
        // Oyun başında akıntı görselini matristeki doğru kareye yerleştir
        OltaMiniGame oyun = FindFirstObjectByType<OltaMiniGame>();
        if (oyun != null && oyun.satirlar != null && oyun.satirlar.Length > satir)
        {
            if (oyun.satirlar[satir].sutunlar != null && oyun.satirlar[satir].sutunlar.Length > sutun)
            {
                Transform kareTransform = oyun.satirlar[satir].sutunlar[sutun];
                if (kareTransform != null)
                {
                    transform.position = new Vector3(kareTransform.position.x, kareTransform.position.y, transform.position.z);
                }
            }
        }
    }

    public Vector2Int GetItmeVektoru()
    {
        int sDegisim = 0;
        int stDegisim = 0;

        switch (itmeYonu)
        {
            case ItmeYonu.Yukari: sDegisim = 1 * itmeMesafe; break;
            case ItmeYonu.Asagi:  sDegisim = -1 * itmeMesafe; break;
            case ItmeYonu.Sol:    stDegisim = -1 * itmeMesafe; break;
            case ItmeYonu.Sag:    stDegisim = 1 * itmeMesafe; break;
        }

        return new Vector2Int(sDegisim, stDegisim);
    }
}