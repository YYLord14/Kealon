using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
KULLANIM REHBERİ (Kaydırmalı Yapboz - Sliding Puzzle):
1. Canvas'ta bir panel oluşturup ona "GridLayoutGroup" ekleyin (3x3 olacak şekilde satır/sütun ayarlarını yapın).2. O panelin içine 9 adet "Image" (Buton özellikli) objesi koyun.3. Bu scripti GridLayoutGroup'un olduğu panele veya başka bir yönetici objeye atayın.4. "puzzleParcalari" listesine o 9 objenin Transform'unu sırasıyla sürükleyin.5. Son (9.) objenin görselini kapatın (veya boş bir resim atayın) ki boşluk olsun.6. Script başladığında parçaları otomatik olarak karıştıracak ve çözülebilir bir hale getirecektir.7. Objelerin Button OnClick eventine "ParcayaTiklandi(parcaTransform)" şeklinde veya koddan otomatik bağlanmasını sağlayabilirsiniz. (Script otomatik bağlar)
*/

public class PicturePuzzleManager : MonoBehaviour
{
    [Header("Puzzle Ayarları")]
    public Transform[] puzzleParcalari = new Transform[9];
    public GameObject sifreliParsomen; // Kazanılacak ödül resmi
    public DoorController bagliKapi; // Bulmaca bitiminde açılacak kapı/durum

    private int boslukIndex = 8; // 9. parça boşluk (0-8 arası)

    private void Start()
    {
        // Butonlara tıklama eventi ekle
        for (int i = 0; i < puzzleParcalari.Length; i++)
        {
            Transform parcaTransform = puzzleParcalari[i]; // ÖNEMLİ: Referansı döngü içinde sabitliyoruz
            Button btn = parcaTransform.GetComponent<Button>();
            if (btn == null) btn = parcaTransform.gameObject.AddComponent<Button>();

            // onClick tetiklendiğinde dizideki o anki index'i değil, doğrudan objenin kendisini gönderiyoruz
            btn.onClick.AddListener(() => ParcayaTiklandi(parcaTransform));
        }

        // Çözülebilir kalması için rastgele geçerli hamleler yaparak karıştır
        Karistir();
    }

    private void Karistir()
    {
        int karistirmaAdimi = 150;
        for (int i = 0; i < karistirmaAdimi; i++)
        {
            List<int> komsular = GecerliKomsulariBul(boslukIndex);
            int rastgeleKomsununIndexi = komsular[Random.Range(0, komsular.Count)];
            YerDegistirIndex(boslukIndex, rastgeleKomsununIndexi);
        }
    }

    public void ParcayaTiklandi(Transform tiklananParca)
    {
        int tiklananIndex = tiklananParca.GetSiblingIndex();

        // Eğer tıklanan parça, boşluğun geçerli bir komşusuysa yer değiştir
        if (GecerliKomsulariBul(boslukIndex).Contains(tiklananIndex))
        {
            YerDegistirIndex(tiklananIndex, boslukIndex);
            OyunBittiMiKontrolEt();
        }
    }

    private void YerDegistirIndex(int index1, int index2)
    {
        Transform parca1 = puzzleParcalari[index1];
        Transform parca2 = puzzleParcalari[index2];

        // Sibling indexlerini yer değiştir (GridLayoutGroup içindeki sırayı değiştirir)
        int gercekSira1 = parca1.GetSiblingIndex();
        int gercekSira2 = parca2.GetSiblingIndex();

        parca1.SetSiblingIndex(gercekSira2);
        parca2.SetSiblingIndex(gercekSira1);

        // Dizideki yerlerini de güncelle
        puzzleParcalari[index1] = parca2;
        puzzleParcalari[index2] = parca1;

        if (index1 == boslukIndex) boslukIndex = index2;
        else if (index2 == boslukIndex) boslukIndex = index1;
    }

    private List<int> GecerliKomsulariBul(int index)
    {
        List<int> komsular = new List<int>();
        int satir = index / 3;
        int sutun = index % 3;

        // Üst komşu
        if (satir > 0) komsular.Add(index - 3);
        // Alt komşu
        if (satir < 2) komsular.Add(index + 3);
        // Sol komşu
        if (sutun > 0) komsular.Add(index - 1);
        // Sağ komşu
        if (sutun < 2) komsular.Add(index + 1);

        return komsular;
    }

    private void OyunBittiMiKontrolEt()
    {
        bool bitti = true;
        for (int i = 0; i < puzzleParcalari.Length; i++)
        {
            if (puzzleParcalari[i].name != "Parca" + i)
            {
                bitti = false;
                break;
            }
        }

        if (bitti)
        {
            Debug.Log("Puzzle Çözüldü!");
            if (sifreliParsomen != null)
            {
                sifreliParsomen.SetActive(true); // Ödülü göster (istediğin özellik zaten kodda var)
            }
            if (bagliKapi != null)
            {
                bagliKapi.BulmacaTamamlandi();
            }

            // gameObject.SetActive(false); yerine artık sağa kaydırma yapıyoruz.
            // UI elementi (Canvas içinde) olduğu için RectTransform kullanıyoruz:
            RectTransform rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                // Şimdilik sadece pozisyonu anında sağa çekiyoruz. (İleride buraya animasyon kodu eklenecek)
                rect.anchoredPosition += new Vector2(500f, 0f);
            }
            else
            {
                // Eğer Canvas objesi değilse normal Transform
                transform.position += new Vector3(10f, 0f, 0f);
            }
        }
    }
}
