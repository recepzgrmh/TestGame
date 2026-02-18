using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Mermi Ayarları")]
    public int damage = 34;      // 3 vuruşta öldürür (34+34+34 = 102)
    public float lifeTime = 3f;  // 3 saniye sonra yok olur

    void Start()
    {
        // Mermi hiçbir şeye çarpmazsa 3 saniye sonra kendiliğinden yok olsun
        Destroy(gameObject, lifeTime); 
    }

    // Hem Trigger hem Collision (Fiziksel çarpışma) ihtimaline karşı ikisini de yazdım.
    // Böylece "Is Trigger" açık da olsa kapalı da olsa çalışır.

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    // Asıl vuruş işlemini yapan fonksiyon
    void HandleCollision(GameObject hitObject)
    {
        // 1. Oyuncuya çarparsa (kendini vurma) -> Yoksay
        if (hitObject.CompareTag("Player"))
        {
            return; 
        }

        // 2. Düşmana çarparsa -> Hasar ver ve yok ol
        if (hitObject.CompareTag("Enemy"))
        {
            // Düşman scriptini bul
            Enemy enemyScript = hitObject.GetComponent<Enemy>();
            
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage);
            }
            else
            {
                // Eğer düşman scriptini bulamazsa konsola hata basar
                Debug.LogError("HATA: Vurduğun objede 'Enemy' scripti yok! Obje adı: " + hitObject.name);
            }
            
            // Mermiyi yok et
            Destroy(gameObject);
        }
        // 3. Duvara veya Zemine çarparsa -> Yok ol
        else if (hitObject.CompareTag("Wall") || hitObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}