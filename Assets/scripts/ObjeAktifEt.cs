using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti, tıklandığında kapalı bir objeyi görünür yapmak için herhangi bir tıklanabilir objeye ekleyin.
2. Inspector'da 'acilacakObje' kısmına sahnede görünür yapmak istediğiniz objeyi sürükleyin.
3. Nesnenin tıklanabilmesi için üzerinde Collider olmalıdır.
*/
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