using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AynaliIsikBulmacasi : MonoBehaviour
{
    [Header("Bileşenler")]
    public LineRenderer isikCizici;
    public Transform isikKaynagi;

    [Header("Işık Ayarları")]
    public Vector2 baslangicYonu = Vector2.down;
    public int maxYansimaSayisi = 10;
    public float maxMesafe = 50f;
    public LayerMask etkilesimKatmani;

    [Header("Hedef ve Kazanma")]
    public GameObject hedefObjesi;
    public bool bulmacaCozuldu = false;

    [Header("Işık Hedefe Ulaşınca Açılacak Gizli Nesneler")]
    [Tooltip("Işık hedefe ulaştığında görünür/aktif kılınacak objeleri buraya sürükleyin.")]
    public List<GameObject> acilacakGizliNesneler = new List<GameObject>();

    private void Start()
    {
        // Oyun başladığında listedeki tüm gizli nesneleri pasif (görünmez) yapıyoruz
        GizliNesneleriGizle();
    }

    private void Update()
    {
        IsinCiz();
    }

    private void IsinCiz()
    {
        if (isikCizici == null || isikKaynagi == null) return;

        List<Vector3> noktaListesi = new List<Vector3>();
        noktaListesi.Add(isikKaynagi.position);

        Vector2 suAnkiPos = isikKaynagi.position;
        Vector2 suAnkiYon = baslangicYonu.normalized;

        bool hedefeUlasti = false;

        for (int i = 0; i < maxYansimaSayisi; i++)
        {
            Vector2 origin = suAnkiPos + (suAnkiYon * 0.05f);
            RaycastHit2D hit = Physics2D.Raycast(origin, suAnkiYon, maxMesafe, etkilesimKatmani);

            if (hit.collider != null)
            {
                noktaListesi.Add(hit.point);

                // 1. Hedefe çarptı mı?
                if (hedefObjesi != null && hit.collider.gameObject == hedefObjesi)
                {
                    hedefeUlasti = true;
                    break;
                }

                // 2. Aynaya çarptıysa yansıt
                if (hit.collider.CompareTag("Ayna"))
                {
                    suAnkiYon = Vector2.Reflect(suAnkiYon, hit.normal);
                    suAnkiPos = hit.point;
                }
                // 3. Mat bir Engele veya Duvara çarptıysa IŞIK KESİLİR
                else
                {
                    break;
                }
            }
            else
            {
                noktaListesi.Add(suAnkiPos + suAnkiYon * maxMesafe);
                break;
            }
        }

        isikCizici.positionCount = noktaListesi.Count;
        for (int k = 0; k < noktaListesi.Count; k++)
        {
            isikCizici.SetPosition(k, noktaListesi[k]);
        }

        // --- HEDEF KONTROLÜ VE TETİKLEME ---
        if (hedefeUlasti && !bulmacaCozuldu)
        {
            bulmacaCozuldu = true;
            GizliNesneleriGoster();
            Debug.Log("TEBRİKLER! Işık hedefe ulaştı ve gizli nesneler görünür oldu!");
        }
        else if (!hedefeUlasti && bulmacaCozuldu)
        {
            // Eğer oyuncu aynayı çekip ışığı hedeften uzaklaştırırsa nesneleri tekrar gizle
            bulmacaCozuldu = false;
            GizliNesneleriGizle();
        }
    }

    private void GizliNesneleriGoster()
    {
        foreach (GameObject obje in acilacakGizliNesneler)
        {
            if (obje != null)
            {
                obje.SetActive(true);
            }
        }
    }

    private void GizliNesneleriGizle()
    {
        foreach (GameObject obje in acilacakGizliNesneler)
        {
            if (obje != null)
            {
                obje.SetActive(false);
            }
        }
    }
}