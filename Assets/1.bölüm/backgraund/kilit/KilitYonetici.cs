using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KilitYonetici : MonoBehaviour
{
    [Header("Şifre Ayarı (Inspector'dan Girilecek)")]
    [Tooltip("Doğru basılması gereken 5 düğmenin ID sırası (Örn: 0, 3, 1, 7, 4)")]
    public List<int> dogruSira = new List<int>();

    [Header("Sahne Bağlantıları")]
    [Tooltip("Sahnemizdeki 8 düğmenin hepsini buraya sürükleyin")]
    public List<Dugme> tumDugmeler = new List<Dugme>();

    [Tooltip("5 doğru basış yapıldığında belirecek olan ortadaki nesne")]
    public GameObject ortadakiNesne;

    [Header("Durum Renkleri")]
    public Color dogruBasmaRengi = Color.green;
    public Color kilitCozulduRengi = Color.blue;
    public Color hataliSiraRengi = Color.red;

    private int mevcutAdimIndex = 0;
    private bool kilitCozuldu = false;
    private bool girdiKilitli = false;

    private void Start()
    {
        if (ortadakiNesne != null)
            ortadakiNesne.SetActive(false); // Başlangıçta nesneyi gizle
    }

    public void DugmeyeBasildi(Dugme basilanDugme)
    {
        if (kilitCozuldu || girdiKilitli) return;

        // Basılan düğme sıradaki doğru düğme mi?
        if (mevcutAdimIndex < dogruSira.Count && basilanDugme.dugmeID == dogruSira[mevcutAdimIndex])
        {
            // DOĞRU ADIM
            basilanDugme.TiklandiIsaretle(true);
            basilanDugme.RenkAyarla(dogruBasmaRengi);
            mevcutAdimIndex++;

            // Şifrenin tamamı doğru basıldı mı?
            if (mevcutAdimIndex >= dogruSira.Count)
            {
                KilitCozulduMekanigi();
            }
        }
        else
        {
            // YANLIŞ ADIM
            StartCoroutine(HataliGirdiRoutine());
        }
    }

    private void KilitCozulduMekanigi()
    {
        kilitCozuldu = true;

        // Tüm butonları mavi yap
        foreach (Dugme d in tumDugmeler)
        {
            if (d != null)
            {
                d.TiklandiIsaretle(true);
                d.RenkAyarla(kilitCozulduRengi);
            }
        }

        // Ortadaki nesneyi görünür yap
        if (ortadakiNesne != null)
        {
            ortadakiNesne.SetActive(true);
        }

        Debug.Log("Kilit Başarıyla Çözüldü!");
    }

    private IEnumerator HataliGirdiRoutine()
    {
        girdiKilitli = true;

        // Tüm butonları kırmızı yap
        foreach (Dugme d in tumDugmeler)
        {
            if (d != null)
                d.RenkAyarla(hataliSiraRengi);
        }

        yield return new WaitForSeconds(1.0f); // 1 saniye kırmızı kalsın

        // Tüm butonları ve adımları sıfırla
        mevcutAdimIndex = 0;
        foreach (Dugme d in tumDugmeler)
        {
            if (d != null)
                d.Sifirla();
        }

        girdiKilitli = false;
    }
}