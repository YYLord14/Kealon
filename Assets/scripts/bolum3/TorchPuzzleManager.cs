using UnityEngine;

/*
KULLANIM REHBERİ:
1. Sahnede boş bir GameObject oluşturup adını "TorchPuzzleManager" yapın.
2. Bu scripti içine atın.
3. Sahnede InteractableTorch.cs eklediğiniz meşaleler tıklandığında otomatik olarak bu Manager'a haber verecektir.
*/
public class TorchPuzzleManager : MonoBehaviour
{
    public static TorchPuzzleManager Instance;

    [Header("Şifre Çözüldüğünde Açılacak Kapı / Obje")]
    public GameObject gizliKapi;
    public DoorController bagliKapi; // Bulmaca bitiminde açılacak kapı/durum

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// InteractableTorch scriptleri tıklandığında kendi ID'leri ve durumlarıyla bu fonksiyonu çağırır.
    /// </summary>
    public void MesaleDurumuDegisti(int mesaleID, bool yaniyorMu)
    {
        Debug.Log($"Meşale {mesaleID} durumu değişti. Yanıyor mu: {yaniyorMu}");
        
        SifreyiKontrolEt();
    }

    private void SifreyiKontrolEt()
    {
        // Burada şifre algoritmanızı yazabilirsiniz. Örnek olarak:
        // if (Meşale1.yaniyorMu && !Meşale2.yaniyorMu ...) 
        // { 
        //     gizliKapi.SetActive(false); 
        //     if (bagliKapi != null)
        //     {
        //         bagliKapi.BulmacaTamamlandi();
        //     }
        // }
    }
}
