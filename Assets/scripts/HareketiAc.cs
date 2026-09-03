using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, tıklandığında oyuncunun hareketini tekrar açmasını istediğiniz nesneye ekleyin.
2. Örneğin, bir bulmacadan veya arayüzden çıkış butonuna eklenebilir.
3. Objenin tıklanabilmesi için üzerinde mutlaka bir Collider bulunmalıdır.
*/
public class HareketiAc : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (Playermovement.Instance != null)
        {
            Playermovement.Instance.canMove = true;
            Debug.Log("Bulmacadan çıkıldı: Karakter hareket girdileri (WASD/Oklar) tekrar açıldı.");
        }
    }
}