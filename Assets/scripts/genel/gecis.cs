using UnityEngine;
using UnityEngine.SceneManagement;

public class SahneGecisi : MonoBehaviour
{
    [Header("Geçiş Türü")]
    [Tooltip("Eğer bu obje oyundan çıkış butonu/objesi ise işaretle.")]
    public bool oyundanCik = false;

    [Header("Sahne Ayarları (Çıkış Butonu Değilse)")]
    [Tooltip("Geçilecek sahnenin tam adı (Örn: MAHZEN, settings, baslangic)")]
    public string hedefSahneAdi;

    [Header("Tetiklenme Türü")]
    [Tooltip("Karakter objenin/portalın alanına girince otomatik geçsin mi?")]
    public bool temasIleGec = false;

    [Tooltip("Objeye veya görsele mouse ile tıklandığında geçsin mi?")]
    public bool tiklamaIleGec = true;


    // --- 1. MOUSE ILE TIKLANDIĞINDA (2D/3D Objeler için) ---
    private void OnMouseDown()
    {
        if (tiklamaIleGec)
        {
            IslemYap();
        }
    }

    // --- 2. TEMAS ILE (2D Collider Trigger için) ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (temasIleGec && other.CompareTag("Player"))
        {
            IslemYap();
        }
    }

    // --- 3. TEMAS ILE (3D Collider Trigger için) ---
    private void OnTriggerEnter(Collider other)
    {
        if (temasIleGec && other.CompareTag("Player"))
        {
            IslemYap();
        }
    }

    // --- 4. UI BUTONU VEYA MANUEL ÇAĞIRMA İÇİN ---
    public void IslemYap()
    {
        if (oyundanCik)
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Editor'da testi durdurur
            #else
            Application.Quit(); // Build alınmış oyunu kapatır
            #endif
        }
        else
        {
            if (!string.IsNullOrEmpty(hedefSahneAdi))
            {
                SceneManager.LoadScene(hedefSahneAdi);
            }
            else
            {
                Debug.LogWarning("Geçiş yapılacak sahne adı boş bırakılmış!");
            }
        }
    }
}