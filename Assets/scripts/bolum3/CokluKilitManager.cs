using UnityEngine;
using UnityEngine.Events;

/*
KULLANIM REHBERİ:
1. Bu scripti vidaların veya kilitlerin bulunduğu ana objeye (örneğin Panel) atayın.2. "Gereken Kilit Sayisi"nı belirleyin (Örn: 4 vida için 4).3. Vidaların kendi PlayerInteraction scriptlerindeki "Kullanılınca Silinsin" tikini KALDIRIN (ilk vidadan silinmemesi için).4. Vidaların "Etkilesime Girilince" (UnityEvent) kısmına + diyerek bu scriptin olduğu objeyi sürükleyin ve "CokluKilitManager -> KilitAcildi()" fonksiyonunu seçin.5. "Silinecek Esya " kısmına resimi atın.*/

public class CokluKilitManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public int gerekenKilitSayisi = 4;
    private int acilanKilitSayisi = 0;

    [Header("Envanterden Silinecek Eşya (Opsiyonel)")]
    [Tooltip("4 kilit de açıldıktan sonra silinecek eşyanın resmini buraya sürükleyin")]
    public Sprite silinecekEsya;

    [Header("Tüm Kilitler Açılınca Olacaklar")]
    public UnityEvent TumKilitlerAcilinca;

    // Her bir vida/kilit açıldığında diğer scriptler tarafından bu çağrılır
    public void KilitAcildi()
    {
        acilanKilitSayisi++;

        Debug.Log("Kilit açıldı! Kalan: " + (gerekenKilitSayisi - acilanKilitSayisi));

        if (acilanKilitSayisi >= gerekenKilitSayisi)
        {
            Debug.Log("Tüm kilitler açıldı! İşlem tamam.");

            // 1. Tornavidayı artık tamamen sil
            if (silinecekEsya != null && InventoryManager.Instance != null)
            {
                InventoryManager.Instance.EsyaSil(silinecekEsya.name);
                Debug.Log(silinecekEsya.name + " envanterden silindi.");
            }

            // 2. Kapağın açılabilir hale gelmesi gibi diğer UnityEvent'leri çalıştır
            TumKilitlerAcilinca?.Invoke();
        }
    }
}
