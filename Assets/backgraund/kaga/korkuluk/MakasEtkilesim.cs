using UnityEngine;

public class MakasEtkilesim : MonoBehaviour
{
    private void OnMouseDown()
    {
        // 1. Çiftçiyi bul ve Geri Yürüt
        KoyluEtkilesim ciftci = FindFirstObjectByType<KoyluEtkilesim>(FindObjectsInactive.Include);
        if (ciftci != null)
        {
            ciftci.GeriDon();
            Debug.Log("Çiftçiye geri dön emri verildi!");
        }
        else
        {
            Debug.LogError("Sahnede KoyluEtkilesim scriptli çiftçi bulunamadı!");
        }

        // 2. Makası Yok Et
        Destroy(gameObject);
    }
}