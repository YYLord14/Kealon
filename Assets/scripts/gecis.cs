using UnityEngine;
using UnityEngine.SceneManagement; // Sahneleri yönetmek için bu kütüphane şarttır!

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti sahneleri yönetecek bir objeye (örneğin SceneManager objesi) ekleyin.
2. 'OyunaBaslaVeyaDevamEt' fonksiyonunu Ana Menü'deki Oyna butonunun OnClick olayına bağlayarak kayıtlı oyuna devam edilmesini sağlayabilirsiniz.
3. Bölüm geçişlerinde 'SahneyiKaydet("yeni_sahne_adi")' fonksiyonunu çağırarak oyuncunun ilerlemesini kaydedebilirsiniz.
*/
public class Sahnegecisi : MonoBehaviour
{
    
    public void OyunaBaslaVeyaDevamEt()
    {
        // "SonKaydedilenSahne" adında bir kayıt var mı diye kontrol ediyoruz
        if (PlayerPrefs.HasKey("SonKaydedilenSahne"))
        {
            // Eğer varsa, o sahnenin adını hafızadan çekiyoruz
            string yuklenecekSahne = PlayerPrefs.GetString("SonKaydedilenSahne");
            
            Debug.Log("Kayıt bulundu! Yüklenen Sahne: " + yuklenecekSahne);
            SceneManager.LoadScene(yuklenecekSahne);
        }
        else
        {
            // Eğer hiç kayıt yoksa (oyun ilk kez açılıyorsa) 1. bölümden başlatıyoruz
            Debug.Log("Kayıt bulunamadı, oyun baştan başlıyor.");
            SceneManager.LoadScene("gunesli_tarlalar");
        }
    }

    // Oyuncu yeni bir sahneye/bölüme geçtiğinde BU FONKSİYONU ÇAĞIRACAKSINIZ
    // Örnek kullanım: SahneGecisYoneticisi.SahneyiKaydet("degirmen_ici");
    public void SahneyiKaydet(string sahneAdi)
    {
        PlayerPrefs.SetString("SonKaydedilenSahne", sahneAdi);
        PlayerPrefs.Save(); // Veriyi diske kesin olarak yazar
        Debug.Log("Oyun başarıyla kaydedildi! Sahne: " + sahneAdi);
    }

    // İleride menüye "Sıfırla" veya "Yeni Oyun" butonu koymak isterseniz bunu kullanabilirsiniz
    public void KayitlariSifirla()
    {
        PlayerPrefs.DeleteKey("SonKaydedilenSahne");
        Debug.Log("Kayıtlar silindi!");
    }


    public void About()
    {
        SceneManager.LoadScene("hakkinda");

    }

    public void Settings()
    {
        SceneManager.LoadScene("Settings");
    }

    public void OyundanCikisYap()
    {
    // Oyun derlenip bilgisayara kurulduğunda (Build alındığında) oyunu kapatır
    Application.Quit(); 

    // ÖNEMLİ: Application.Quit() editör içinde çalışırken oyunu durdurmaz.
    // Kodun çalışıp çalışmadığını Unity Editöründe test edebilmek için alt satırı ekliyoruz:
    Debug.Log("Oyundan çıkış yapıldı!"); 
    }


    public void BulmacadanGeriDon()
    {
        Debug.Log("Bulmacadan çıkılıyor, ana haritaya geri dönülüyor...");
        
        // Oyuncuyu çitin olduğu ana sahneye geri gönderiyoruz
        SceneManager.LoadScene("gunesli_tarlalar");
    }


}