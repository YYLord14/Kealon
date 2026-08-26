using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelVerisi
{
    public string levelAdi = "Level 1";
    public GameObject levelKoku;
    public GameObject cozunceAcilacakObje;
}

public class AynaLevelYoneticisi : MonoBehaviour
{
    [Header("Bulmaca Referansı")]
    public AynaliIsikBulmacasi isikBulmacasi;

    [Header("Seviyeler Dizisi")]
    public List<LevelVerisi> leveller = new List<LevelVerisi>();

    [Header("Geçiş Ayarları")]
    public float levelGecisGecikmesi = 1.5f;

    [HideInInspector]
    public int mevcutLevelIndex = 0;
    
    private bool gecisYapiliyor = false;

    private void Start()
    {
        LevelLeriDuzenle();
    }

    private void Update()
    {
        if (isikBulmacasi == null || gecisYapiliyor) return;

        if (isikBulmacasi.bulmacaCozuldu)
        {
            StartCoroutine(SonrakiLeveleGecRoutine());
        }
    }

    private void LevelLeriDuzenle()
    {
        if (leveller == null || leveller.Count == 0) return;

        for (int i = 0; i < leveller.Count; i++)
        {
            bool aktifMi = (i == mevcutLevelIndex);

            if (leveller[i].levelKoku != null)
                leveller[i].levelKoku.SetActive(aktifMi);

            if (leveller[i].cozunceAcilacakObje != null && i >= mevcutLevelIndex)
                leveller[i].cozunceAcilacakObje.SetActive(false);
        }

        MevcutLeveliGuncelle();
    }

    private void MevcutLeveliGuncelle()
    {
        if (leveller != null && mevcutLevelIndex < leveller.Count && isikBulmacasi != null)
        {
            isikBulmacasi.bulmacaCozuldu = false;

            if (isikBulmacasi.acilacakGizliNesneler != null)
            {
                isikBulmacasi.acilacakGizliNesneler.Clear();
                if (leveller[mevcutLevelIndex].cozunceAcilacakObje != null)
                {
                    isikBulmacasi.acilacakGizliNesneler.Add(leveller[mevcutLevelIndex].cozunceAcilacakObje);
                }
            }

            if (leveller[mevcutLevelIndex].levelKoku != null)
            {
                Transform hedef = leveller[mevcutLevelIndex].levelKoku.transform.Find("hedefobjesi");
                if (hedef != null)
                {
                    isikBulmacasi.hedefObjesi = hedef.gameObject;
                }
            }
        }
    }

    private IEnumerator SonrakiLeveleGecRoutine()
    {
        gecisYapiliyor = true;

        if (leveller[mevcutLevelIndex].cozunceAcilacakObje != null)
        {
            leveller[mevcutLevelIndex].cozunceAcilacakObje.SetActive(true);
        }

        yield return new WaitForSeconds(levelGecisGecikmesi);

        if (mevcutLevelIndex < leveller.Count - 1)
        {
            if (leveller[mevcutLevelIndex].levelKoku != null)
                leveller[mevcutLevelIndex].levelKoku.SetActive(false);

            mevcutLevelIndex++;

            if (leveller[mevcutLevelIndex].levelKoku != null)
                leveller[mevcutLevelIndex].levelKoku.SetActive(true);

            MevcutLeveliGuncelle();
        }

        gecisYapiliyor = false;
    }
}