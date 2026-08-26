using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct DuvarVerisi
{
    [Tooltip("Duvarın Bir Tarafındaki Kare")]
    public int kare1Satir;
    public int kare1Sutun;

    [Tooltip("Duvarın Diğer Tarafındaki Kare")]
    public int kare2Satir;
    public int kare2Sutun;
}

public class OltaMiniGame : MonoBehaviour
{
    [System.Serializable]
    public struct SatirVerisi
    {
        [Tooltip("Bu satırdaki 7 adet kare objesini soldan sağa sırayla sürükleyin.")]
        public Transform[] sutunlar;
    }

    [Header("Izgara Kareleri (Element 0 = EN ALT SATIR!)")]
    public SatirVerisi[] satirlar = new SatirVerisi[5];

    [Header("Geçişi Engellenecek Duvarlar")]
    public List<DuvarVerisi> duvarlar = new List<DuvarVerisi>();

    [Header("Olta Başlangıç Noktası (Matris Koordinatı)")]
    public int baslangicOltaSatir = 2;
    public int baslangicOltaSutun = 0;

    [HideInInspector] public int oltaSatir;
    [HideInInspector] public int oltaSutun;

    [Header("Hedef Noktası (Şişede Gemi)")]
    public int hedefSatir = 2;
    public int hedefSutun = 6;

    [Header("Sahne Objeleri")]
    public Transform oltaUcuObjesi;
    public Transform sisedeGemiObjesi;

    [Header("Kurbağa Listesi")]
    public List<KurbagaHareketi> kurbagalar = new List<KurbagaHareketi>();

    [Header("Akıntı Listesi")]
    public List<AkintiKaresi> akintilar = new List<AkintiKaresi>();

    [Header("Hareket Ayarları")]
    public float oltaKaymaHizi = 6f;

    [Header("Mini Oyun Durumu")]
    public bool oyunAktifMi = false;

    private bool beklemeModundaMi = false;
    private bool oltaKayiyorMu = false;
    private Coroutine oltaKaymaCoroutine;

    private void Start()
    {
        SifirlaVeBaslat();
        GemiPozisyonunuKonumlandir();
    }

    public void SifirlaVeBaslat()
    {
        if (oltaKaymaCoroutine != null) StopCoroutine(oltaKaymaCoroutine);

        beklemeModundaMi = false;
        oltaKayiyorMu = false;

        oltaSatir = baslangicOltaSatir;
        oltaSutun = baslangicOltaSutun;

        OltaAnlikKonumaIsinla();

        foreach (KurbagaHareketi kurbaga in kurbagalar)
        {
            if (kurbaga != null)
            {
                kurbaga.IlkKonumlandir(this);
            }
        }
    }

    private void Update()
    {
        if (!oyunAktifMi || beklemeModundaMi || oltaKayiyorMu) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            HareketiDene(1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            HareketiDene(-1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            HareketiDene(0, -1);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            HareketiDene(0, 1);
        }
    }

    private void HareketiDene(int satirDegisimi, int sutunDegisimi)
    {
        int yeniSatir = oltaSatir + satirDegisimi;
        int yeniSutun = oltaSutun + sutunDegisimi;

        // 1. Izgara Sınırı Kontrolü
        if (yeniSatir >= 0 && yeniSatir < satirlar.Length && yeniSutun >= 0 && yeniSutun < 7)
        {
            if (satirlar[yeniSatir].sutunlar == null || yeniSutun >= satirlar[yeniSatir].sutunlar.Length)
                return;

            // 2. DUVAR KONTROLÜ (İki kare arasında duvar var mı?)
            if (DuvarVarMi(oltaSatir, oltaSutun, yeniSatir, yeniSutun))
            {
                Debug.Log("Burada duvar var, geçemezsin!");
                return; // Hareketi iptal et
            }

            oltaSatir = yeniSatir;
            oltaSutun = yeniSutun;

            AkintiKontroluOlta();
            OltaKaydirarakGuncelle();
        }
    }

    // İki kare arasında duvar olup olmadığını kontrol eden fonksiyon
    public bool DuvarVarMi(int s1, int st1, int s2, int st2)
    {
        foreach (DuvarVerisi d in duvarlar)
        {
            // Duvar çift yönlüdür (1'den 2'ye veya 2'den 1'e geçişi engeller)
            if ((d.kare1Satir == s1 && d.kare1Sutun == st1 && d.kare2Satir == s2 && d.kare2Sutun == st2) ||
                (d.kare1Satir == s2 && d.kare1Sutun == st2 && d.kare2Satir == s1 && d.kare2Sutun == st1))
            {
                return true;
            }
        }
        return false;
    }

    private void OltaKaydirarakGuncelle()
    {
        Vector3 hedefPos = GetOltaTargetWorldPosition();
        if (oltaKaymaCoroutine != null) StopCoroutine(oltaKaymaCoroutine);
        oltaKaymaCoroutine = StartCoroutine(OltaKaymaRoutine(hedefPos));
    }

    private IEnumerator OltaKaymaRoutine(Vector3 hedefPos)
    {
        oltaKayiyorMu = true;

        if (oltaUcuObjesi != null)
        {
            Vector3 baslangicPos = oltaUcuObjesi.position;
            float mesafe = Vector3.Distance(baslangicPos, hedefPos);

            if (mesafe > 0.01f)
            {
                float gecenSure = 0f;
                float toplamSure = mesafe / oltaKaymaHizi;

                while (gecenSure < toplamSure)
                {
                    gecenSure += Time.deltaTime;
                    float t = Mathf.Clamp01(gecenSure / toplamSure);

                    oltaUcuObjesi.position = Vector3.Lerp(baslangicPos, hedefPos, t);
                    yield return null;
                }

                oltaUcuObjesi.position = hedefPos;
            }
        }

        oltaKayiyorMu = false;

        AdimSonrasiKontrolleriYap();
    }

    private void AdimSonrasiKontrolleriYap()
    {
        if (CakismaVarMi())
        {
            StartCoroutine(YenidenBaslatGecikmeli());
            return;
        }

        if (KazanmaKontrolu())
        {
            return;
        }

        foreach (KurbagaHareketi kurbaga in kurbagalar)
        {
            if (kurbaga != null)
            {
                kurbaga.RastgeleAdimAt();
                AkintiKontroluKurbaga(kurbaga);
            }
        }

        if (CakismaVarMi())
        {
            StartCoroutine(YenidenBaslatGecikmeli());
        }
    }

    private IEnumerator YenidenBaslatGecikmeli()
    {
        beklemeModundaMi = true;
        Debug.Log("Çakışma gerçekleşti! 1 saniye bekleniyor...");

        yield return new WaitForSeconds(1.0f);

        SifirlaVeBaslat();
    }

    private void AkintiKontroluOlta()
    {
        AkintiKaresi basilanAkinti = AkintiBul(oltaSatir, oltaSutun);
        int guvenlik = 10;

        while (basilanAkinti != null && guvenlik > 0)
        {
            Vector2Int itme = basilanAkinti.GetItmeVektoru();
            int hedefS = Mathf.Clamp(oltaSatir + itme.x, 0, satirlar.Length - 1);
            int hedefSt = Mathf.Clamp(oltaSutun + itme.y, 0, 6);

            // Akıntı duvardan geçiremez
            if (DuvarVarMi(oltaSatir, oltaSutun, hedefS, hedefSt)) break;

            if (hedefS == oltaSatir && hedefSt == oltaSutun) break;

            oltaSatir = hedefS;
            oltaSutun = hedefSt;

            basilanAkinti = AkintiBul(oltaSatir, oltaSutun);
            guvenlik--;
        }
    }

    private void AkintiKontroluKurbaga(KurbagaHareketi kurbaga)
    {
        AkintiKaresi basilanAkinti = AkintiBul(kurbaga.kurbagaSatir, kurbaga.kurbagaSutun);
        int guvenlik = 10;

        while (basilanAkinti != null && guvenlik > 0)
        {
            Vector2Int itme = basilanAkinti.GetItmeVektoru();
            int hedefS = Mathf.Clamp(kurbaga.kurbagaSatir + itme.x, 0, satirlar.Length - 1);
            int hedefSt = Mathf.Clamp(kurbaga.kurbagaSutun + itme.y, 0, 6);

            if (DuvarVarMi(kurbaga.kurbagaSatir, kurbaga.kurbagaSutun, hedefS, hedefSt)) break;

            if (hedefS == kurbaga.kurbagaSatir && hedefSt == kurbaga.kurbagaSutun) break;

            kurbaga.kurbagaSatir = hedefS;
            kurbaga.kurbagaSutun = hedefSt;
            kurbaga.KonumuGuncelle();

            basilanAkinti = AkintiBul(kurbaga.kurbagaSatir, kurbaga.kurbagaSutun);
            guvenlik--;
        }
    }

    private AkintiKaresi AkintiBul(int s, int st)
    {
        foreach (AkintiKaresi akinti in akintilar)
        {
            if (akinti != null && akinti.satir == s && akinti.sutun == st)
            {
                return akinti;
            }
        }
        return null;
    }

    private bool CakismaVarMi()
    {
        foreach (KurbagaHareketi kurbaga in kurbagalar)
        {
            if (kurbaga != null)
            {
                if (oltaSatir == kurbaga.kurbagaSatir && oltaSutun == kurbaga.kurbagaSutun)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private Vector3 GetOltaTargetWorldPosition()
    {
        if (satirlar != null && satirlar.Length > oltaSatir)
        {
            if (satirlar[oltaSatir].sutunlar != null && satirlar[oltaSatir].sutunlar.Length > oltaSutun)
            {
                Transform hedefHucre = satirlar[oltaSatir].sutunlar[oltaSutun];
                if (hedefHucre != null && oltaUcuObjesi != null)
                {
                    return new Vector3(hedefHucre.position.x, hedefHucre.position.y, oltaUcuObjesi.position.z);
                }
            }
        }
        return oltaUcuObjesi != null ? oltaUcuObjesi.position : Vector3.zero;
    }

    private void OltaAnlikKonumaIsinla()
    {
        if (oltaUcuObjesi != null)
        {
            oltaUcuObjesi.position = GetOltaTargetWorldPosition();
        }
    }

    private void GemiPozisyonunuKonumlandir()
    {
        if (satirlar != null && satirlar.Length > hedefSatir)
        {
            if (satirlar[hedefSatir].sutunlar != null && satirlar[hedefSatir].sutunlar.Length > hedefSutun)
            {
                Transform gemiKaresi = satirlar[hedefSatir].sutunlar[hedefSutun];
                if (gemiKaresi != null && sisedeGemiObjesi != null)
                {
                    sisedeGemiObjesi.position = new Vector3(gemiKaresi.position.x, gemiKaresi.position.y, sisedeGemiObjesi.position.z);
                }
            }
        }
    }

    private bool KazanmaKontrolu()
    {
        if (oltaSatir == hedefSatir && oltaSutun == hedefSutun)
        {
            Debug.Log("Tebrikler! Gemiyi yakaladınız.");
            oyunAktifMi = false;

            if (sisedeGemiObjesi != null)
            {
                GemiLiSise gemiScripti = sisedeGemiObjesi.GetComponent<GemiLiSise>();
                if (gemiScripti != null)
                {
                    gemiScripti.bulmacaCozulduMu = true;
                }
            }
            return true;
        }
        return false;
    }

    public void OyunHareketiniAc()
    {
        oyunAktifMi = true;
    }

    public void OyunHareketiniKapat()
    {
        oyunAktifMi = false;
    }
}