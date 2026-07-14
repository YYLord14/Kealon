using UnityEngine;

public class OltaMiniGame : MonoBehaviour
{
    [System.Serializable]
    public struct SatirVerisi
    {
        [Tooltip("Bu satırdaki 7 adet kare objesini soldan sağa sırayla sürükleyin.")]
        public Transform[] sutunlar; //
    }

    [Header("Izgara Kareleri")]
    public SatirVerisi[] satirlar = new SatirVerisi[5]; //[cite: 3]

    [Header("Başlangıç Noktası (Matris Koordinatı)")]
    public int oltaSatir = 2; //[cite: 3]
    public int oltaSutun = 0; //[cite: 3]

    [Header("Hedef Noktası (Şişede Gemi)")]
    public int hedefSatir = 2; //[cite: 3]
    public int hedefSutun = 6; //[cite: 3]

    [Header("Sahne Objeleri (Transform)")]
    public Transform oltaUcuObjesi; //[cite: 3]
    [Tooltip("Sahnede duran gemi objesinin Transform bileşenini buraya sürükleyin.")]
    public Transform sisedeGemiObjesi; //[cite: 3]

    [Header("Mini Oyun Durumu")]
    [Tooltip("Olta ucunun yön tuşlarıyla hareket edip edemeyeceğini belirler.")]
    public bool oyunAktifMi = false; // Hatanın çözümü için eklenen eksik değişken!

    void Start()
    {
        // Gemi nesnesini oyun başında otomatik olarak hedef karenin tam üzerine ışınlıyoruz!
        GemiPozisyonunuKonumlandir(); //[cite: 3]
        
        // Olta ucunu başlangıç karesine yerleştir
        OltaDünyaPozisyonunuGuncelle(); //[cite: 3]
    }

    void Update()
    {
        // EĞER OYUN AKTİF DEĞİLSE yön tuşlarının çalışmasını engelle!
        if (!oyunAktifMi) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            HareketiDene(1, 0); //[cite: 3]
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            HareketiDene(-1, 0); //[cite: 3]
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            HareketiDene(0, -1); //[cite: 3]
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            HareketiDene(0, 1); //[cite: 3]
        }
    }

    void HareketiDene(int satirDegisimi, int sutunDegisimi)
    {
        int yeniSatir = oltaSatir + satirDegisimi; //[cite: 3]
        int yeniSutun = oltaSutun + sutunDegisimi; //[cite: 3]

        if (yeniSatir >= 0 && yeniSatir < 5 && yeniSutun >= 0 && yeniSutun < 7) //[cite: 3]
        {
            oltaSatir = yeniSatir; //[cite: 3]
            oltaSutun = yeniSutun; //[cite: 3]

            OltaDünyaPozisyonunuGuncelle(); //[cite: 3]
            KazanmaKontrolu(); //[cite: 3]
        }
    }

    void OltaDünyaPozisyonunuGuncelle()
    {
        if (satirlar == null || satirlar.Length <= oltaSatir) return; //[cite: 3]
        if (satirlar[oltaSatir].sutunlar == null || satirlar[oltaSatir].sutunlar.Length <= oltaSutun) return; //[cite: 3]

        Transform hedefHucre = satirlar[oltaSatir].sutunlar[oltaSutun]; //[cite: 3]
        
        if (hedefHucre != null && oltaUcuObjesi != null) //[cite: 3]
        {
            oltaUcuObjesi.position = new Vector3(hedefHucre.position.x, hedefHucre.position.y, oltaUcuObjesi.position.z); //[cite: 3]
        }
    }

    void GemiPozisyonunuKonumlandir()
    {
        // Güvenlik kontrolleri ile gemiyi hedef kareye ışınlama
        if (satirlar != null && satirlar.Length > hedefSatir) //[cite: 3]
        {
            if (satirlar[hedefSatir].sutunlar != null && satirlar[hedefSatir].sutunlar.Length > hedefSutun) //[cite: 3]
            {
                Transform gemiKaresi = satirlar[hedefSatir].sutunlar[hedefSutun]; //[cite: 3]
                if (gemiKaresi != null && sisedeGemiObjesi != null) //[cite: 3]
                {
                    // Gemiyi tam olarak hedef kare objesinin merkezine yerleştiriyoruz
                    sisedeGemiObjesi.position = new Vector3(gemiKaresi.position.x, gemiKaresi.position.y, sisedeGemiObjesi.position.z); //[cite: 3]
                    Debug.Log("Şişede Gemi hedef kareye başarıyla yerleştirildi."); //[cite: 3]
                }
            }
        }
    }

    void KazanmaKontrolu()
    {
        if (oltaSatir == hedefSatir && oltaSutun == hedefSutun) //[cite: 3]
        {
            Debug.Log("Olta ucu geminin üstüne geldi! Kazanma aşamasına geçildi."); //[cite: 3]
            
            // Kazanıldığı an yön tuşlarıyla oynamayı otomatik kapatıyoruz
            oyunAktifMi = false;

            // Sahnede geminin üzerindeki GemiLiSise bileşenini bulup etkileşime açıyoruz
            if (sisedeGemiObjesi != null) //[cite: 3]
            {
                GemiLiSise gemiScripti = sisedeGemiObjesi.GetComponent<GemiLiSise>(); //[cite: 3]
                if (gemiScripti != null) //[cite: 3]
                {
                    gemiScripti.bulmacaCozulduMu = true; //[cite: 3]
                    Debug.Log("Şişede Gemi artık tıklanabilir durumda!"); //[cite: 3]
                }
            }
        }
    }

    public void OyunHareketiniAc()
    {
        oyunAktifMi = true; //[cite: 3]
        Debug.Log("Olta mini oyun hareketleri aktif edildi."); //[cite: 3]
    }

    public void OyunHareketiniKapat()
    {
        oyunAktifMi = false; //[cite: 3]
        Debug.Log("Olta mini oyun hareketleri kapatıldı."); //[cite: 3]
    }
}