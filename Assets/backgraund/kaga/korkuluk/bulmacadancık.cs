using UnityEngine;

public class KorkulukCikisKontrol : MonoBehaviour
{
    private void OnMouseDown()
    {
        // 1. Korkuluk tamamlandı mı kontrol et
        if (KorkulukKontrol.Instance != null && KorkulukKontrol.Instance.korkulukBittiMi)
        {
            // 2. Bittiyse KoyluEtkilesim scriptine sahip çiftçiyi bul ve harekete geçir
            KoyluEtkilesim ciftci = FindFirstObjectByType<KoyluEtkilesim>();
            
            if (ciftci != null)
            {
                ciftci.KovuluguBiterHareketeGec();
                Debug.Log("Korkuluk bittiği için çiftçi harekete geçirildi!");
            }
            else
            {
                Debug.LogWarning("Sahnede KoyluEtkilesim scripti atanmış çiftçi bulunamadı!");
            }
        }
    }
}