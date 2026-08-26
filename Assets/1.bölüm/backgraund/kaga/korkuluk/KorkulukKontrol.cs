using UnityEngine;

public class KorkulukKontrol : MonoBehaviour
{
    public static KorkulukKontrol Instance { get; private set; }

    [Header("Değişecek Ana Görseller")]
    public GameObject eskiCubukObjesi;
    public GameObject yeniKorkulukObjesi;

    [HideInInspector]
    public bool korkulukBittiMi = false; // Çarpı butonunun ve köylünün kontrol edeceği durum!

    private int yerlestirilenParcaSayisi = 0;
    private const int TOPLAM_GEREKEN_PARCA = 3;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (yeniKorkulukObjesi != null) yeniKorkulukObjesi.SetActive(false);
        if (eskiCubukObjesi != null) eskiCubukObjesi.SetActive(true);
    }

    public void ParcaEklendi()
    {
        yerlestirilenParcaSayisi++;

        if (yerlestirilenParcaSayisi >= TOPLAM_GEREKEN_PARCA)
        {
            KorkuluguTamamla();
        }
    }

    private void KorkuluguTamamla()
    {
        Debug.Log("Korkuluk başarıyla tamamlandı!");

        korkulukBittiMi = true; // Durumu true yapıyoruz

        if (eskiCubukObjesi != null) eskiCubukObjesi.SetActive(false);
        if (yeniKorkulukObjesi != null) yeniKorkulukObjesi.SetActive(true);
    }
}