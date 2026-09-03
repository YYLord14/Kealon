using UnityEngine;

/*
KULLANIM REHBERİ (NASIL KULLANACAĞIZ?):
1. Bu scripti oyuncunun kontrol edeceği ana karaktere (Kealon) ekleyin.
2. Inspector'da 'moveSpeed' kısmından karakterin hareket hızını ayarlayın.
3. Diğer scriptler (bulmacalar vb.) karakteri kilitlemek için 'Playermovement.Instance.canMove = false;' komutunu kullanır.
4. Karakterin Animator ve SpriteRenderer bileşenleri otomatik algılanır ve yön tuşlarına (WASD/Oklar) göre animasyonlar oynatılır.
*/
public class Playermovement : MonoBehaviour
{
    // Dışarıdaki scriptlerin erişebilmesi için statik bir Instance oluşturuyoruz
    public static Playermovement Instance { get; private set; }

    public float moveSpeed = 5f;
    [HideInInspector] public bool canMove = true; // HAREKET KİLİDİ DEĞİŞKENİ

    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;

    void Awake()
    {
        Instance = this; // Diğer kodların bu scripte kolayca ulaşmasını sağlar
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (PlayerPrefs.HasKey("PlayerX") && PlayerPrefs.HasKey("PlayerY"))
        {
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            transform.position = new Vector3(x, y, transform.position.z);
            
            PlayerPrefs.DeleteKey("PlayerX");
            PlayerPrefs.DeleteKey("PlayerY");
        }
    }

    void Update()
    {
        // EĞER HAREKET KİLİTLENDİYSE: Yön tuşlarını tamamen işlevsiz kıl, karakteri durdur ve çık
        if (!canMove)
        {
            movement = Vector2.zero;
            if (anim != null) anim.SetFloat("Speed", 0f); // Animasyonu da durdurur
            return; 
        }

        // Klavye (WASD / Ok Tuşları) girdilerini alıyoruz
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (movement.x < 0)
        {
            spriteRenderer.flipX = true;
        }

        if (movement.x != 0 || movement.y != 0)
        {
            anim.SetFloat("Speed", 1f);
        }
        else
        {
            anim.SetFloat("Speed", 0f);
        }
    }

    void FixedUpdate()
    {
        // Eğer hareket kilitliyse fiziksel olarak da hareket etmesin
        if (!canMove) return;

        transform.Translate(movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}