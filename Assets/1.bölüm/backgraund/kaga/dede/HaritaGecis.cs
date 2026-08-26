using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için gerekli kütüphane

public class HaritaGecis : MonoBehaviour
{
    [Header("Hedef Sahne")]
    public string sahneAdi = "gecicisahne"; // Inspector'dan da değiştirilebilir

    private void OnMouseDown()
    {
        HaritayaTiklandi();
    }

    public void HaritayaTiklandi()
    {
        // İmleç haritadan çıkarken takılı kalmasın diye varsayılana döndür
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        // Belirtilen sahneye geçiş yap
        SceneManager.LoadScene(sahneAdi);
    }
}