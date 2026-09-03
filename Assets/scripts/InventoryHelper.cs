using UnityEngine;
using UnityEngine.UI;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu statik bir sınıftır, herhangi bir oyun objesine eklenmez.
2. Diğer scriptler içinden, örneğin "InventoryHelper.EsyaVarMi('esya_adi')" şeklinde çağrılarak envanter kontrolü yapılmasını sağlar.
3. "InventoryHelper.EsyaSil('esya_adi')" ile envanterdeki eşyanın silinmesini sağlar.
*/
public static class InventoryHelper
{
    // Envanterde kerpeten var mı diye slotlardaki resim isimlerini kontrol eder
    public static bool EsyaVarMi(string esyaAdi)
    {
        if (InventoryManager.Instance == null || InventoryManager.Instance.slots == null)
        {
            Debug.LogError("InventoryManager sahnede bulunamadı veya slotlar boş!");
            return false;
        }

        // Paylaştığın slots dizisindeki tüm Image bileşenlerini tek tek kontrol ediyoruz
        foreach (Image slot in InventoryManager.Instance.slots)
        {
            // Eğer slotun bir resmi varsa ve o resmin adı aradığımız eşya adı ile aynıysa
            if (slot != null && slot.sprite != null && slot.sprite.name == esyaAdi)
            {
                return true; // Kerpeten bulundu!
            }
        }
        return false; // Envanterde yok
    }

    // İşimiz bitince kerpeteni envanterden tamamen siler
    public static void EsyaSil(string esyaAdi)
    {
        if (InventoryManager.Instance == null || InventoryManager.Instance.slots == null) return;

        foreach (Image slot in InventoryManager.Instance.slots)
        {
            if (slot != null && slot.sprite != null && slot.sprite.name == esyaAdi)
            {
                slot.sprite = null; // Resmi kaldırıyoruz
                
                // Eğer slot boşalınca tamamen şeffaf (görünmez) olmasını istersen alpha'yı 0 yapıyoruz:
                slot.color = new Color(1f, 1f, 1f, 0f); 
                
                Debug.Log(esyaAdi + " kullanıldı ve envanterden silindi.");
                break;
            }
        }
    }
}