using UnityEngine;

public class ObjeAktifEt : MonoBehaviour
{
    [Header("Açılacak Obje")]
    public GameObject acilacakObje; // Sahnede görünür kılmak istediğin obje

    private void OnMouseDown()
    {
        ObjeyiAc();
    }

    public void ObjeyiAc()
    {
        if (acilacakObje != null)
        {
            acilacakObje.SetActive(true); // Objeyi görünür yap
        }
    }
}