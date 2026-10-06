using UnityEngine;

/*
KULLANIM REHBERİ:
1. Sahnede boş bir GameObject oluşturup adını "TorchPuzzleManager" yapın.2. Bu scripti içine atın.3. Sahnede InteractableTorch.cs eklediğiniz meşaleler tıklandığında otomatik olarak bu Manager'a haber verecektir.*/
public class TorchPuzzleManager : MonoBehaviour
{
    public static TorchPuzzleManager Instance;

    [Header("Şifre Ayarları")]
    [Tooltip("Sahnede toplam kaç meşale var? (ID'ler 0, 1, 2, 3 olmalı)")]
    public int toplamMesaleSayisi = 4;
    [Tooltip("Kaç meşalenin yanık olması gerekiyor?")]
    public int yanacakMesaleSayisi = 2;

    [Header("Şifre Çözüldüğünde Açılacak Kapı / Obje")]
    public GameObject gizliKapi;
    public DoorController bagliKapi; // Bulmaca bitiminde açılacak kapı/durum

    // Arka planda tutulan şifre ve mevcut durum dizileri
    private bool[] dogruSifre;
    private bool[] mevcutDurum;
    private bool sifreCozuldu = false;

    private void Awake()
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

    private void Start()
    {
        dogruSifre = new bool[toplamMesaleSayisi];
        mevcutDurum = new bool[toplamMesaleSayisi];
        RastgeleSifreOlustur();
    }

    private void RastgeleSifreOlustur()
    {
        // 1. Önce hepsini kapalı (false) yap
        for (int i = 0; i < toplamMesaleSayisi; i++)
        {
            dogruSifre[i] = false;
        }

        // 2. Belirlenen sayı kadar (Örn: 2) rastgele meşaleyi açık (true) yap
        int sayac = 0;
        while (sayac < yanacakMesaleSayisi)
        {
            int rastgeleIndex = Random.Range(0, toplamMesaleSayisi);
            if (!dogruSifre[rastgeleIndex])
            {
                dogruSifre[rastgeleIndex] = true;
                sayac++;
            }
        }

        // TEST / İPUCU İÇİN: Konsola şifreyi yazdırır. İsterseniz bu diziyi başka bir scriptte (kağıt okuma vb.) kullanabilirsiniz.
        string sifreYazisi = "Oluşturulan Meşale Şifresi: ";
        for (int i = 0; i < toplamMesaleSayisi; i++)
        {
            sifreYazisi += (dogruSifre[i] ? $"[M{i}: YANIK] " : $"[M{i}: SÖNÜK] ");
        }
        Debug.Log(sifreYazisi);
    }

    public void MesaleDurumuDegisti(int mesaleID, bool yaniyorMu)
    {
        if (sifreCozuldu) return;

        // ID'nin dizi sınırlarında olup olmadığını kontrol et
        if (mesaleID >= 0 && mesaleID < toplamMesaleSayisi)
        {
            mevcutDurum[mesaleID] = yaniyorMu;
        }
        else
        {
            Debug.LogWarning($"Meşale ID'si hatalı! {mesaleID} değeri 0 ile {toplamMesaleSayisi - 1} arasında olmalı.");
            return;
        }

        SifreyiKontrolEt();
    }

    private void SifreyiKontrolEt()
    {
        if (sifreCozuldu) return;

        bool hepsiDogru = true;
        for (int i = 0; i < toplamMesaleSayisi; i++)
        {
            if (mevcutDurum[i] != dogruSifre[i])
            {
                hepsiDogru = false;
                break;
            }
        }

        if (hepsiDogru)
        {
            Debug.Log("Harika! Meşale Şifresi Çözüldü!");
            sifreCozuldu = true;

            // Gizli kapıyı aç veya yok et
            if (gizliKapi != null)
            {
                gizliKapi.SetActive(true); 
            }
            // Diğer kapı/seviye olaylarını tetikle
            if (bagliKapi != null)
            {
                bagliKapi.BulmacaTamamlandi();
            }
        }
    }
}
