using UnityEngine;

public class ObjeKapat : MonoBehaviour
{
    [Header("Kapatılacak Obje")]
    public GameObject kapatilacakObje; // Sahnede gizlemek istediğin obje

    private void OnMouseDown()
    {
        ObjeyiKapat();
    }

    public void ObjeyiKapat()
    {
        if (kapatilacakObje != null)
        {
            kapatilacakObje.SetActive(false); // Objeyi gizle
        }
    }
}