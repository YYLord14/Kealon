using UnityEngine;

/*
KULLANIM REHBERİ:
1. Sahnede çıkış noktasını kapatacak olan bulut/engel objenizi (veya karanlık kareyi) seçin.
2. Bu objede bir SpriteRenderer (görsel) ve bir BoxCollider2D (tıklamayı engellemek için) olduğundan emin olun.
3. Bu scripti (ExitCloudManager.cs) objeye ekleyin.
4. Son bulmaca çözüldüğünde veya çıkış açılmaya hak kazanıldığında, bulmacanın kendi scripti içerisinden 
   bu objeye ulaşıp "CikisiAc()" fonksiyonunu çağırın.
*/
public class ExitCloudManager : MonoBehaviour
{
    private SpriteRenderer bulutGorseli;
    private BoxCollider2D bulutCollider;

    private void Awake()
    {
        bulutGorseli = GetComponent<SpriteRenderer>();
        bulutCollider = GetComponent<BoxCollider2D>();
    }

    /// <summary>
    /// Bu fonksiyon çağrıldığında bulut görünmez olur ve çarpışma özelliği kapanır, böylece altındaki asıl çıkış kapısına ulaşılabilir.
    /// </summary>
    public void CikisiAc()
    {
        if (bulutGorseli != null)
        {
            bulutGorseli.enabled = false;
        }
        
        if (bulutCollider != null)
        {
            bulutCollider.enabled = false;
        }
        
        Debug.Log("Çıkış engeli (bulut) kaldırıldı! Artık asıl çıkışa tıklanabilir.");
    }
}
