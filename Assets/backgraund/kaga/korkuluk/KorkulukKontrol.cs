using UnityEngine;

public class KorkulukKontrol : MonoBehaviour
{
    public static KorkulukKontrol Instance { get; private set; }

    [Header("Değişecek Ana Görseller")]
    [Tooltip("Ana oyundaki o eski, tek başına duran çubuk nesnesi.")]
    public GameObject eskiCubukObjesi;
    
    [Tooltip("Bulmaca bittiğinde ana oyunda görünecek olan bitmiş, sapasağlam korkuluk nesnesi.")]
    public GameObject yeniKorkulukObjesi;

    private int yerlestirilenParcaSayisi = 0;
    private const int TOPLAM_GEREKEN_PARCA = 3;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Başlangıçta yeni korkuluk kapalı olmalı, eski çubuk açık olmalı
        if (yeniKorkulukObjesi != null) yeniKorkulukObjesi.SetActive(false);
        if (eskiCubukObjesi != null) eskiCubukObjesi.SetActive(true);
    }

    /// <summary>
    /// Her parça yerleştirildiğinde bu fonksiyon çağrılır.
    /// </summary>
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
        Debug.Log("Tebrikler! Korkuluk başarıyla tamamlandı.");

        // Eski çubuğu kapat, yerine bitmiş korkuluğu aç
        if (eskiCubukObjesi != null) eskiCubukObjesi.SetActive(false);
        if (yeniKorkulukObjesi != null) yeniKorkulukObjesi.SetActive(true);

        // İsteğe bağlı: Burada kamerayı otomatik olarak ana oyuna geri döndürebiliriz!
        // Veya oyuncunun sağ üstteki 'X' butonuna basarak çıkmasını bekleyebilirsin.
    }
}