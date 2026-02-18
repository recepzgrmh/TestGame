using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Ayarlar")]
    public float speed = 2f;
    public int maxHealth = 100; // Canı 100 olsun
    public int coinDrop = 10;   // 10 Para versin
    public int xpDrop = 20;     // 20 XP versin (YENİ)

    private int currentHealth;
    private Transform player;

    void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;
        
        // Oyuncuya doğru git
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );
    }

    // Hasar Alma Fonksiyonu
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Öldü mü?
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 1. PARA VER (Eski Özellik)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(coinDrop);
        }

        // 2. XP VER (YENİ EKLENEN ÖZELLİK - Slot Makinesi İçin)
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddXp(xpDrop);
        }
        
        // 3. YOK OL
        Destroy(gameObject);
    }

    // Oyuncuya Çarpma (Kamikaze)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(20);
            }

            // Çarpınca da ölsün ve XP vermesin (veya istersen Die() çağırabilirsin)
            Destroy(gameObject);
        }
    }
}