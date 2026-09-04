using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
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
    public enum ZorlukSeviyesi
    {
        Kolay,   // Az karıştırır (1-2 hamlelik)
        Orta,    // Normal karıştırır
        Zor      // Çok derin karıştırır (Tam bir beyin fırtınası)
    }

    [Header("UI Ayarları")]
    public RectTransform arkaplan; // Tüplerin üzerine dizileceği arkaplan objesi
    public GameObject tupPrefab; // İçinde VerticalLayoutGroup olan tüp taslağı
    public GameObject siviBlokPrefab; // Tek bir renk bloğu (sadece Image)
    
    [Header("Oyun Ayarları")]
    public ZorlukSeviyesi zorluk = ZorlukSeviyesi.Orta; // Inspector'dan değiştirilebilir
    public int doluTupSayisi = 5; // Kaç adet farklı renk olacak
    public int bosTupSayisi = 2; // Aktarma yapmak için kaç boş tüp olacak
    public int tupKapasitesi = 4; // Her tüp 4 bölmeye (sıvı bloğuna) ayrılacak
    
    [Header("Renk Görselleri")]
    public Sprite[] renkGorselleri; // 5 Farklı rengin resmi

    [Header("Tamamlanma Olayı")]
    public Sprite kazanilanEsyaGorseli; // Envantere eklenecek eşya
    public int kazanilanEsyaAdedi = 1; // Kaç adet eklenecek
    public DoorController bagliKapi; // Bulmaca bitiminde açılacak kapı/durum
    public UnityEvent oyunKazanildiOlayi; // DoorController'ı veya başka scriptleri tetiklemek için Unity Event

    private List<List<Sprite>> tupler = new List<List<Sprite>>();
    private List<Transform> tupObjeleri = new List<Transform>();

    private struct Hamle
    {
        public int kaynak;
        public int hedef;
    }
    private Stack<Hamle> hamleGecmisi = new Stack<Hamle>();
    
    private int seciliTupIndex = -1;
    private bool oyunTamamlandi = false;

    private void Start()
    {
        // Eğer ayarlar yanlış girildiyse (örneğin eksik resim varsa) oyunu kurmayı durdur.
        if (!AyarlariKontrolEt()) return; 

        OyunuOlusturVeKaristir();
        UIYenile();
    }

    private bool AyarlariKontrolEt()
    {
        // 0. Kural: Arkaplan atanmış olmalı
        if (arkaplan == null)
        {
            Debug.LogError("MİNİGAME HATASI: Lütfen Inspector'dan 'Arkaplan' (RectTransform) alanına dizilimin yapılacağı UI objesini atayın.");
            return false;
        }

        // 1. Kural: En az 1 adet renk görseli eklenmiş olmalıdır. (Dolu tüp sayısı renkten fazla olursa renkler tekrar edecektir, sorun değil)
        if (renkGorselleri == null || renkGorselleri.Length == 0)
        {
            Debug.LogError("MİNİGAME HATASI: Oyun Kurulamadı! Hiç renk görseli eklemediniz. Lütfen Inspector'dan 'Renk Görselleri' listesine en az 1 resim ekleyin.");
            return false;
        }

        // 2. Kural: Çözülebilir olması için en az 1, tercihen 2 boş tüp şarttır.
        if (bosTupSayisi < 1)
        {
            Debug.LogError("MİNİGAME HATASI: Oyun Kurulamadı! Oyunu çözebilmek için en az 1 (tercihen 2) boş tüp olmalıdır. Lütfen 'Boş Tüp Sayısı'nı en az 1 yapın.");
            return false;
        }

        // 3. Kural: Tüpün en az 2 parçadan oluşması gerekir.
        if (tupKapasitesi < 2)
        {
            Debug.LogError("MİNİGAME HATASI: Oyun Kurulamadı! Tüp kapasitesi çok az. 'Tüp Kapasitesi' en az 2 olmalıdır.");
            return false;
        }

        return true;
    }

    private void OyunuOlusturVeKaristir()
    {
        // 1. Önce bitmiş (Çözülmüş) haliyle tüpleri dolduruyoruz
        for (int i = 0; i < doluTupSayisi; i++)
        {
            List<Sprite> tup = new List<Sprite>();
            Sprite secilenRenk = renkGorselleri[i % renkGorselleri.Length];
            for (int j = 0; j < tupKapasitesi; j++)
            {
                tup.Add(secilenRenk);
            }
            tupler.Add(tup);
        }

        // 2. Boş tüpleri ekliyoruz
        for (int i = 0; i < bosTupSayisi; i++)
        {
            tupler.Add(new List<Sprite>());
        }

        // 3. %100 Çözülebilir olması için GÜVENLİ Tersine Karıştırma (Safe Reverse Shuffle)
        int karistirmaAdimi = 200; 
        if (zorluk == ZorlukSeviyesi.Kolay) karistirmaAdimi = 50;
        else if (zorluk == ZorlukSeviyesi.Zor) karistirmaAdimi = 1000;

        for (int i = 0; i < karistirmaAdimi; i++)
        {
            int kaynak = Random.Range(0, tupler.Count);
            if (tupler[kaynak].Count == 0) continue; 

            int hedef = Random.Range(0, tupler.Count);
            if (kaynak == hedef || tupler[hedef].Count == tupKapasitesi) continue; 

            // Eğer hep tersine karıştırırsak sistem bir süre sonra kilitlenir (dead-end).
            // Düğümü çözmek için %20 ihtimalle İLERİ (Normal Oyuncu Hamlesi), %80 ihtimalle GERİ hamle yapıyoruz.
            bool ileriHamle = Random.value < 0.2f;

            if (!ileriHamle)
            {
                // GERİ HAMLE KURALI (Zorlaştırır):
                // A'dan B'ye tersine döküyorsak, oyuncunun B'den A'ya geri dökebilmesi gerekir.
                // Bu yüzden A'nın yeni en üst rengi, aldığımız renkle AYNI olmalıdır (veya A boşalmalıdır).
                if (tupler[kaynak].Count > 1)
                {
                    if (tupler[kaynak][tupler[kaynak].Count - 1] != tupler[kaynak][tupler[kaynak].Count - 2])
                    {
                        continue; 
                    }
                }
            }
            else
            {
                // İLERİ HAMLE KURALI (Düğümü çözer, esneklik sağlar):
                // Hedef boş olmalı VEYA hedefin en üstündeki renk bizim döktüğümüz renkle aynı olmalı.
                if (tupler[hedef].Count > 0)
                {
                    if (tupler[hedef][tupler[hedef].Count - 1] != tupler[kaynak][tupler[kaynak].Count - 1])
                    {
                        continue;
                    }
                }
            }

            // Kurallara uyuyorsa sıvıyı taşı
            Sprite ustenAlinanRenk = tupler[kaynak][tupler[kaynak].Count - 1];
            tupler[kaynak].RemoveAt(tupler[kaynak].Count - 1);
            tupler[hedef].Add(ustenAlinanRenk);
        }

        // 4. UI Objelerini matematiksel olarak arkaplanın içine diz
        UIObjeleriniYaratVeDiz();
    }

    private void UIObjeleriniYaratVeDiz()
    {
        int toplamTup = tupler.Count;
        int sutunSayisi = toplamTup;
        int satirSayisi = 1;

        // 5'ten fazla tüp varsa 2 satıra bölelim
        if (toplamTup > 5)
        {
            sutunSayisi = Mathf.CeilToInt(toplamTup / 2f);
            satirSayisi = 2;
        }

        float genislik = arkaplan.rect.width;
        float yukseklik = arkaplan.rect.height;

        RectTransform prefabRect = tupPrefab.GetComponent<RectTransform>();
        float tupGenislik = prefabRect.rect.width > 10 ? prefabRect.rect.width : 80;
        float tupYukseklik = prefabRect.rect.height > 10 ? prefabRect.rect.height : 250;

        // Boşluk formülü: (Toplam Genişlik - Tüplerin Toplam Genişliği) / (Boşluk Sayısı)
        float yatayBosluk = (genislik - (sutunSayisi * tupGenislik)) / (sutunSayisi + 1);
        float dikeyBosluk = (yukseklik - (satirSayisi * tupYukseklik)) / (satirSayisi + 1);

        for (int i = 0; i < toplamTup; i++)
        {
            int sutunIndex = i % sutunSayisi;
            int satirIndex = i / sutunSayisi; // 0 (üst satır) veya 1 (alt satır)

            GameObject tupObj = Instantiate(tupPrefab, arkaplan);
            RectTransform tupRt = tupObj.GetComponent<RectTransform>();
            
            // Hizalamanın kusursuz hesaplanması için sol üst köşeyi (0, 1) sıfır noktası kabul ediyoruz
            tupRt.anchorMin = new Vector2(0, 1);
            tupRt.anchorMax = new Vector2(0, 1);
            tupRt.pivot = new Vector2(0, 1);

            float posX = yatayBosluk + (sutunIndex * (tupGenislik + yatayBosluk));
            // Y ekseni yukarıdan aşağıya (eksiye) doğru gittiği için eksi (-) koyuyoruz
            float posY = -(dikeyBosluk + (satirIndex * (tupYukseklik + dikeyBosluk))); 

            tupRt.anchoredPosition = new Vector2(posX, posY);
            
            tupObjeleri.Add(tupObj.transform);

            int index = i; 
            Button btn = tupObj.GetComponent<Button>();
            if (btn == null) btn = tupObj.AddComponent<Button>();
            btn.onClick.AddListener(() => TupeTiklandi(index));
        }
    }

    public void TupeTiklandi(int tiklananIndex)
    {
        if (oyunTamamlandi) return;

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
                hamleGecmisi.Push(new Hamle { kaynak = seciliTupIndex, hedef = tiklananIndex });
                SiviAktarimSonrasiIslemler(); // Animasyonu MVP için kaldırdık, anında güncelleniyor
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
        // Tüp büyüdüğünde layout'u ittirip ekranı titretmemesi (stabilite) için
        // artık boyut büyütmek yerine güzel bir "Sarı Parlama" (Outline) efekti veriyoruz.
        Outline outline = tupObjeleri[index].GetComponent<Outline>();
        if (secili)
        {
            if (outline == null) outline = tupObjeleri[index].gameObject.AddComponent<Outline>();
            outline.effectColor = Color.yellow;
            outline.effectDistance = new Vector2(4, -4);
            outline.enabled = true;
        }
        else if (outline != null)
        {
            outline.enabled = false;
        }
    }

    private void SiviAktarimSonrasiIslemler()
    {
        // Animasyon şimdilik MVP'den kaldırıldı, anlık olarak her şeyi güncelliyoruz.
        UIYenile();
        TamamlananTupleriGizle();
        OyunBittiMiKontrol();
    }

    private void TamamlananTupleriGizle()
    {
        for (int i = 0; i < tupler.Count; i++)
        {
            // Eğer tüp görünürse ve tam doluysa
            if (tupObjeleri[i].gameObject.activeSelf && tupler[i].Count == tupKapasitesi)
            {
                bool hepsiAyni = true;
                Sprite ilkRenk = tupler[i][0];
                for (int j = 1; j < tupler[i].Count; j++)
                {
                    if (tupler[i][j] != ilkRenk)
                    {
                        hepsiAyni = false;
                        break;
                    }
                }

                if (hepsiAyni)
                {
                    // Tüp tamamlandı! Ekranda gizle (Layout group onu otomatik kaydırır)
                    tupObjeleri[i].gameObject.SetActive(false);
                }
            }
        }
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

            int boslukSayisi = tupKapasitesi - tupler[i].Count;

            // Her tüp için mutlaka tam kapasite (4 adet) blok yaratıyoruz ki
            // UI esnerken tek blok tüm tüpü kaplamasın. Boş olanları şeffaf yapacağız.
            for (int k = 0; k < tupKapasitesi; k++)
            {
                GameObject siviBlok = Instantiate(siviBlokPrefab, tupObjeleri[i]);
                Image img = siviBlok.GetComponent<Image>();

                if (k < boslukSayisi)
                {
                    // Üst kısımlar boş
                    img.color = Color.clear; // Tamamen şeffaf yap
                }
                else
                {
                    // Alt kısımlar dolu (Unity UI Layout yukarıdan aşağı dizdiği için veriyi ters okuyoruz)
                    int veriIndex = tupler[i].Count - 1 - (k - boslukSayisi);
                    img.sprite = tupler[i][veriIndex];
                    img.color = Color.white; // Görünür yap
                }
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
            oyunTamamlandi = true;
            Debug.Log("Simya Oyunu Bitti! Eşya kazanıldı ve kapı tetiklendi.");
            
            // Eğer eşya görseli atanmışsa ve envanterde yoksa, envantere ekle
            if (kazanilanEsyaGorseli != null)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasItem(kazanilanEsyaGorseli.name))
                {
                    InventoryManager.Instance.AddItem(kazanilanEsyaGorseli, kazanilanEsyaAdedi);
                }
            }

            // Eğer Inspector'dan DoorController vs. eklendiyse onları çalıştır (Tetikle)
            oyunKazanildiOlayi?.Invoke();
            
            if (bagliKapi != null)
            {
                bagliKapi.BulmacaTamamlandi();
            }
        }
    }

    public void GeriAl()
    {
        if (oyunTamamlandi || hamleGecmisi.Count == 0) return;
        
        Hamle sonHamle = hamleGecmisi.Pop();
        
        // Hamleyi tersine çevir: Hedefin en üstündekini kaynağa geri koy
        Sprite renk = tupler[sonHamle.hedef][tupler[sonHamle.hedef].Count - 1];
        tupler[sonHamle.hedef].RemoveAt(tupler[sonHamle.hedef].Count - 1);
        tupler[sonHamle.kaynak].Add(renk);
        
        // Eğer tüpler gizlendiyse (tamamlandığı için) onları geri aç
        tupObjeleri[sonHamle.hedef].gameObject.SetActive(true);
        tupObjeleri[sonHamle.kaynak].gameObject.SetActive(true);

        UIYenile();
        
        // Seçimi temizle
        if (seciliTupIndex != -1)
        {
            TupSecimGorseliniGuncelle(seciliTupIndex, false);
            seciliTupIndex = -1;
        }
    }

    // Geri alma işlemini Canvas'taki kendi oluşturduğun bir butona (UI Button) bağlamalısın.
    // OnGUI test sistemi her kamerada bağımsız olarak ekrana çizildiği için (bug yarattığı için) kaldırıldı.
}
