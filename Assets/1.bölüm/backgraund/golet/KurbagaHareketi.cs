using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KurbagaHareketi : MonoBehaviour
{
    [Header("Başlangıç Konumu (Inspector'dan Girilecek)")]
    public int baslangicSatir = 0;
    public int baslangicSutun = 3;

    [HideInInspector] public int kurbagaSatir;
    [HideInInspector] public int kurbagaSutun;

    [Header("Zıplama Görselleri (Sırayla)")]
    public Sprite kareser1_Yerde;
    public Sprite kareser2_Ziplamis;
    public Sprite kareser3_Yerde;

    [Header("Hareket Ayarları")]
    public float kaymaHizi = 4f;

    private SpriteRenderer spriteRenderer;
    private OltaMiniGame miniOyun;
    private Coroutine hareketCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void IlkKonumlandir(OltaMiniGame oyun)
    {
        miniOyun = oyun;
        Sifirla();
    }

    public void Sifirla()
    {
        if (hareketCoroutine != null) StopCoroutine(hareketCoroutine);

        kurbagaSatir = baslangicSatir;
        kurbagaSutun = baslangicSutun;

        if (spriteRenderer != null && kareser1_Yerde != null)
        {
            spriteRenderer.sprite = kareser1_Yerde;
        }

        AnlikKonumaIsinla();
    }

    public void RastgeleAdimAt()
    {
        List<Vector2Int> gecerliYonler = new List<Vector2Int>();

        // Olası 4 yön (Yukarı, Aşağı, Sol, Sağ)
        Vector2Int[] potansiyelYonler = new Vector2Int[]
        {
            new Vector2Int(1, 0),   // Yukarı
            new Vector2Int(-1, 0),  // Aşağı
            new Vector2Int(0, -1),  // Sol
            new Vector2Int(0, 1)    // Sağ
        };

        foreach (Vector2Int yon in potansiyelYonler)
        {
            int hedefS = kurbagaSatir + yon.x;
            int hedefSt = kurbagaSutun + yon.y;

            // 1. Izgara Sınır Kontrolü
            if (hedefS >= 0 && hedefS < 5 && hedefSt >= 0 && hedefSt < 7)
            {
                // 2. Duvar Kontrolü (Aralarında duvar var mı?)
                if (miniOyun != null && !miniOyun.DuvarVarMi(kurbagaSatir, kurbagaSutun, hedefS, hedefSt))
                {
                    gecerliYonler.Add(yon);
                }
            }
        }

        // Sadece engelsiz yönlerden rastgele birini seçip adımlar
        if (gecerliYonler.Count > 0)
        {
            int rastgeleIndex = Random.Range(0, gecerliYonler.Count);
            Vector2Int secilenYon = gecerliYonler[rastgeleIndex];

            kurbagaSatir += secilenYon.x;
            kurbagaSutun += secilenYon.y;

            KayarakHareketiBaslat();
        }
    }

    public void KayarakHareketiBaslat()
    {
        Vector3 hedefPozisyon = GetTargetWorldPosition();

        if (hareketCoroutine != null) StopCoroutine(hareketCoroutine);
        hareketCoroutine = StartCoroutine(KaymaVeAnimasyonRoutine(hedefPozisyon));
    }

    private IEnumerator KaymaVeAnimasyonRoutine(Vector3 hedefPos)
    {
        Vector3 baslangicPos = transform.position;
        float mesafe = Vector3.Distance(baslangicPos, hedefPos);

        if (mesafe < 0.01f) yield break;

        float gecenSure = 0f;
        float toplamSure = mesafe / kaymaHizi;

        while (gecenSure < toplamSure)
        {
            gecenSure += Time.deltaTime;
            float t = Mathf.Clamp01(gecenSure / toplamSure);

            transform.position = Vector3.Lerp(baslangicPos, hedefPos, t);

            if (spriteRenderer != null)
            {
                if (t < 0.25f)
                {
                    if (kareser1_Yerde != null) spriteRenderer.sprite = kareser1_Yerde;
                }
                else if (t >= 0.25f && t < 0.75f)
                {
                    if (kareser2_Ziplamis != null) spriteRenderer.sprite = kareser2_Ziplamis;
                }
                else
                {
                    if (kareser3_Yerde != null) spriteRenderer.sprite = kareser3_Yerde;
                }
            }

            yield return null;
        }

        transform.position = hedefPos;

        if (spriteRenderer != null && kareser1_Yerde != null)
        {
            spriteRenderer.sprite = kareser1_Yerde;
        }
    }

    private Vector3 GetTargetWorldPosition()
    {
        if (miniOyun != null && miniOyun.satirlar != null)
        {
            if (kurbagaSatir >= 0 && kurbagaSatir < miniOyun.satirlar.Length)
            {
                if (miniOyun.satirlar[kurbagaSatir].sutunlar != null && kurbagaSutun < miniOyun.satirlar[kurbagaSatir].sutunlar.Length)
                {
                    Transform hedefHucre = miniOyun.satirlar[kurbagaSatir].sutunlar[kurbagaSutun];
                    if (hedefHucre != null)
                    {
                        return new Vector3(hedefHucre.position.x, hedefHucre.position.y, transform.position.z);
                    }
                }
            }
        }
        return transform.position;
    }

    public void AnlikKonumaIsinla()
    {
        transform.position = GetTargetWorldPosition();
    }

    public void KonumuGuncelle()
    {
        KayarakHareketiBaslat();
    }
}