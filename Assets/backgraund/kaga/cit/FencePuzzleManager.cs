using UnityEngine;

public class FencePuzzleManager : MonoBehaviour
{
    public static FencePuzzleManager Instance { get; private set; }

    [Header("Çit Görsel Ayarları")]
    [Tooltip("Bulmaca ekranındaki sağlam duran çit nesnesi")]
    public GameObject saglamCitObjesi; 
    [Tooltip("Çiviler sökülünce aktif olacak kırık çit nesnesi")]
    public GameObject kirikCitObjesi;

    [Header("Düşecek Toplanabilir Parça")]
    [Tooltip("Çit kırılınca yukarıdan yere düşecek olan envanterlik tahta/çubuk")]
    public GameObject toplanabilirCubukObjesi;   

    private int sokulenCiviSayisi = 0;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Oyun başında kırık çit ve düşecek çubuk gizli olmalı, sadece sağlam çit görünmeli
        if (kirikCitObjesi != null) kirikCitObjesi.SetActive(false);
        if (toplanabilirCubukObjesi != null) toplanabilirCubukObjesi.SetActive(false);
        if (saglamCitObjesi != null) saglamCitObjesi.SetActive(true);
    }

    // Her çivi düştüğünde CiviEtkilesim.cs burayı tetikler
    public void CiviSokuldu()
    {
        sokulenCiviSayisi++;
        Debug.Log("Çivi söküldü! Kalan/Toplam: " + sokulenCiviSayisi + "/6");

        if (sokulenCiviSayisi >= 6)
        {
            CitBulmacasiniCoz();
        }
    }

    void CitBulmacasiniCoz()
    {
        Debug.Log("Harika! 6 çivi de söküldü, sistem tetikleniyor.");

        // 1. Sağlam çiti ortadan kaldırıyoruz
        if (saglamCitObjesi != null) saglamCitObjesi.SetActive(false);

        // 2. Kırık çit görselini açıyoruz
        if (kirikCitObjesi != null) kirikCitObjesi.SetActive(true);

        // 3. Alacağımız çubuğu aktif ediyoruz! Üzerinde Rigidbody2D olduğu için pıt diye aşağı düşecek
        if (toplanabilirCubukObjesi != null)
        {
            toplanabilirCubukObjesi.SetActive(true);
            
            // Düşerken çok hafif gerçekçi sağa sola yalpalasın istersen:
            Rigidbody2D cubukRb = toplanabilirCubukObjesi.GetComponent<Rigidbody2D>();
            if (cubukRb != null)
            {
                cubukRb.AddForce(new Vector2(Random.Range(-0.5f, 0.5f), 1f), ForceMode2D.Impulse);
            }
        }
    }
}