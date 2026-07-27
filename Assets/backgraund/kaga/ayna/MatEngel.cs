using UnityEngine;

public class MatEngel : MonoBehaviour
{
    // Bu scriptin bağlı olduğu obje ışığı soğurur ve engeller.
    // Nesneye Box Collider 2D veya Composite Collider 2D eklemeyi unutma!
    private void Start()
    {
        // Tag "Engel" değilse otomatik olarak ayarlar
        if (!gameObject.CompareTag("Engel"))
        {
            gameObject.tag = "Engel";
        }
    }
}