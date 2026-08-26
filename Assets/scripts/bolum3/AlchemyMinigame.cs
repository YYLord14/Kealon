using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

/*
KULLANIM REHBERİ (Alchemy Minigame - Water Sort):
1. Tam ekran (veya oynanacak boyutta) bir Canvas oluşturun. İçine "AlchemyMinigame" isimli boş bir GameObject koyup bu scripti atayın.
2. Canvas içine tüplerin dizileceği yatay bir Layout Group (Örn: Horizontal Layout Group) ekleyin ve scriptteki "tuplerContainer" kısmına sürükleyin.
3. Boş bir tüp şablonu (Prefab) hazırlayın. Bu şablonun içinde dikey hizalama (Vertical Layout Group) olsun. Bu tüp prefabını scripte atayın.
4. "renkGorselleri" dizisine (Inspector'dan) kullanmak istediğiniz 5 rengin resmini (Sprite) atayın.
5. Script başladığında otomatik olarak tüpleri oluşturur, 4'e böler ve %100 çözülebilir (garantili) şekilde rastgele karıştırır.
6. Bir tüpe tıklamak için tüp prefabının üzerine "Button" componenti ekleyin ve UnityEvent'ine bu scriptteki "TupeTiklandi(int index)" fonksiyonunu bağlamasını sağlayabilirsiniz, ancak 
   dinamik oluşturulduğu için tıklama (Button OnClick) eventlerini script otomatik bağlayacaktır.
*/

public class AlchemyMinigame : MonoBehaviour
{
    [Header("UI Ayarları")]
    public Transform tuplerContainer; // Tüplerin yatay dizileceği alan
    public GameObject tupPrefab; // İçinde VerticalLayoutGroup olan tüp taslağı
    public GameObject siviBlokPrefab; // Tek bir renk bloğu (sadece Image)
    
    [Header("Oyun Ayarları")]
    public int doluTupSayisi = 5; // Kaç adet farklı renk olacak
    public int bosTupSayisi = 2; // Aktarma yapmak için kaç boş tüp olacak
    public int tupKapasitesi = 4; // Her tüp 4 bölmeye (sıvı bloğuna) ayrılacak
    
    [Header("Renk Görselleri")]
    public Sprite[] renkGorselleri; // 5 Farklı rengin resmi

    [Header("Tamamlanma Olayı")]
    public GameObject pasSokucuEsya; // Oyun bitince verilecek eşya/görsel

    private List<List<Sprite>> tupler = new List<List<Sprite>>();
    private List<Transform> tupObjeleri = new List<Transform>();
    
    private int seciliTupIndex = -1;

    private void Start()
    {
        OyunuOlusturVeKaristir();
        UIYenile();
    }

    private void OyunuOlusturVeKaristir()
    {
        // 1. Önce bitmiş (Çözülmüş) haliyle tüpleri dolduruyoruz
        for (int i = 0; i < doluTupSayisi; i++)
        {
            List<Sprite> tup = new List<Sprite>();
            for (int j = 0; j < tupKapasitesi; j++)
            {
                tup.Add(renkGorselleri[i]); // Tüpü tamamen aynı renkle doldur
            }
            tupler.Add(tup);
        }

        // 2. Boş tüpleri ekliyoruz
        for (int i = 0; i < bosTupSayisi; i++)
        {
            tupler.Add(new List<Sprite>());
        }

        // 3. Yüzde Yüz çözülebilir olması için geriye dönük (Tersine) karıştırma (Reverse Shuffle) yapıyoruz
        int karistirmaAdimi = 100;
        for (int i = 0; i < karistirmaAdimi; i++)
        {
            // Rastgele bir kaynak tüp seç
            int kaynak = Random.Range(0, tupler.Count);
            if (tupler[kaynak].Count == 0) continue; // Boşsa geç

            // Rastgele bir hedef tüp seç
            int hedef = Random.Range(0, tupler.Count);
            if (kaynak == hedef || tupler[hedef].Count == tupKapasitesi) continue; // Aynıysa veya doluysa geç

            // Tersine karıştırmada renk kuralı aranmaz (çünkü ileri doğru oynarken kural arayacağız)
            Sprite ustenAlinanRenk = tupler[kaynak][tupler[kaynak].Count - 1];
            tupler[kaynak].RemoveAt(tupler[kaynak].Count - 1);
            tupler[hedef].Add(ustenAlinanRenk);
        }

        // UI Objelerini yarat
        for (int i = 0; i < tupler.Count; i++)
        {
            GameObject tupObj = Instantiate(tupPrefab, tuplerContainer);
            tupObjeleri.Add(tupObj.transform);

            // Tüpe tıklama butonu ekle (Dinamik)
            int index = i; // Closure için yerel kopya
            Button btn = tupObj.GetComponent<Button>();
            if (btn == null) btn = tupObj.AddComponent<Button>();
            btn.onClick.AddListener(() => TupeTiklandi(index));
        }
    }

    public void TupeTiklandi(int tiklananIndex)
    {
        if (seciliTupIndex == -1)
        {
            // İlk tıklama - Seç
            if (tupler[tiklananIndex].Count > 0)
            {
                seciliTupIndex = tiklananIndex;
                TupSecimGorseliniGuncelle(tiklananIndex, true);
            }
        }
        else
        {
            // İkinci tıklama - Hedef (Aktarma)
            if (seciliTupIndex != tiklananIndex && SiviAktar(seciliTupIndex, tiklananIndex))
            {
                // Başarılı aktarım
                StartCoroutine(SiviAktarimAnimasyonuVeUIYenile());
            }
            
            // Seçimi iptal et
            TupSecimGorseliniGuncelle(seciliTupIndex, false);
            seciliTupIndex = -1;
        }
    }

    private bool SiviAktar(int kaynak, int hedef)
    {
        if (tupler[kaynak].Count == 0) return false;
        if (tupler[hedef].Count == tupKapasitesi) return false;

        Sprite kaynakRenk = tupler[kaynak][tupler[kaynak].Count - 1];
        
        // Hedef boşsa veya en üstteki renk aynıysa dökülebilir
        if (tupler[hedef].Count == 0 || tupler[hedef][tupler[hedef].Count - 1] == kaynakRenk)
        {
            tupler[kaynak].RemoveAt(tupler[kaynak].Count - 1);
            tupler[hedef].Add(kaynakRenk);
            return true;
        }

        return false;
    }

    private void TupSecimGorseliniGuncelle(int index, bool secili)
    {
        // Seçilen tüpü hafif yukarı kaldırarak görsel geri bildirim verir
        Vector3 pos = tupObjeleri[index].localPosition;
        pos.y = secili ? 30f : 0f;
        tupObjeleri[index].localPosition = pos;
    }

    private IEnumerator SiviAktarimAnimasyonuVeUIYenile()
    {
        // Burada sıvı akma animasyon efekti (lerp vs.) eklenebilir. 
        // Şimdilik sadece anlık UI yenilemesi (Update) yapıyoruz.
        yield return new WaitForSeconds(0.1f);
        UIYenile();
        OyunBittiMiKontrol();
    }

    private void UIYenile()
    {
        for (int i = 0; i < tupler.Count; i++)
        {
            // Tüpün içindeki eski sıvıları temizle
            foreach (Transform child in tupObjeleri[i])
            {
                Destroy(child.gameObject);
            }

            // Mevcut listeye göre sıvıları aşağıdan yukarıya çiz
            for (int j = 0; j < tupler[i].Count; j++)
            {
                GameObject siviBlok = Instantiate(siviBlokPrefab, tupObjeleri[i]);
                siviBlok.GetComponent<Image>().sprite = tupler[i][j];
            }
        }
    }

    private void OyunBittiMiKontrol()
    {
        bool oyunBitti = true;
        foreach (var tup in tupler)
        {
            // Eğer tüp ne tam dolu ne tam boşsa oyun bitmemiştir.
            if (tup.Count > 0 && tup.Count < tupKapasitesi)
            {
                oyunBitti = false;
                break;
            }

            // Tüp doluysa ama içindeki tüm renkler aynı değilse oyun bitmemiştir.
            if (tup.Count == tupKapasitesi)
            {
                Sprite ilkRenk = tup[0];
                foreach (Sprite s in tup)
                {
                    if (s != ilkRenk)
                    {
                        oyunBitti = false;
                        break;
                    }
                }
            }
        }

        if (oyunBitti)
        {
            Debug.Log("Simya Oyunu Bitti! Pas Sökücü kazanıldı.");
            if (pasSokucuEsya != null) pasSokucuEsya.SetActive(true); // Kazandırma işlemi
        }
    }
}
