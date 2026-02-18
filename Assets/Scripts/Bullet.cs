using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Mermi Ayarları")]
    public float damage = 34f;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime); 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    void HandleCollision(GameObject hitObject)
    {
        if (hitObject.CompareTag("Player")) return; 

        if (hitObject.CompareTag("Enemy"))
        {
            Enemy enemyScript = hitObject.GetComponent<Enemy>();
            
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage);
            }
            
            Destroy(gameObject);
        }
        else if (hitObject.CompareTag("Wall") || hitObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}