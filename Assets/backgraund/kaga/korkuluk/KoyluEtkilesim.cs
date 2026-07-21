using UnityEngine;
using System.Collections;

public class KoyluEtkilesim : MonoBehaviour
{
    public static KoyluEtkilesim Instance { get; private set; }

    [Header("Yürüyüş Ayarları")]
    public float yuruMesafe = 2f;
    public float yuruHizi = 2f;

    [Header("Bileşenler")]
    public Animator koyluAnimator;
    public GameObject makasObjesi;

    private Vector3 baslangicPozisyonu;
    private bool hareketBasladi = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (koyluAnimator == null) koyluAnimator = GetComponent<Animator>();
        
        baslangicPozisyonu = transform.position;

        if (makasObjesi != null) makasObjesi.SetActive(false);
    }

    public void KovuluguBiterHareketeGec()
    {
        if (!hareketBasladi)
        {
            hareketBasladi = true;
            StartCoroutine(CiftciOlayAkisi());
        }
    }

    private IEnumerator CiftciOlayAkisi()
    {
        // 1. Aşağı Yürü
        if (koyluAnimator != null) koyluAnimator.SetBool("iswalking", true);

        Vector3 hedefPozisyon = baslangicPozisyonu + Vector3.down * yuruMesafe;

        while (Vector3.Distance(transform.position, hedefPozisyon) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, hedefPozisyon, yuruHizi * Time.deltaTime);
            yield return null;
        }

        transform.position = hedefPozisyon;
        if (koyluAnimator != null) koyluAnimator.SetBool("iswalking", false);

        // 2. Makası Aç
        if (makasObjesi != null)
        {
            makasObjesi.SetActive(true);
        }
    }

    public void GeriDon()
    {
        StartCoroutine(GeriYuruCoroutine());
    }

    private IEnumerator GeriYuruCoroutine()
    {
        // 1. Geri Yürüyüş
        if (koyluAnimator != null) koyluAnimator.SetBool("iswalking", true);

        while (Vector3.Distance(transform.position, baslangicPozisyonu) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, baslangicPozisyonu, yuruHizi * Time.deltaTime);
            yield return null;
        }

        transform.position = baslangicPozisyonu;
        if (koyluAnimator != null) koyluAnimator.SetBool("iswalking", false);

        Debug.Log("Çiftçi yerine geri döndü!");
    }
}