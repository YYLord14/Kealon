using UnityEngine;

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