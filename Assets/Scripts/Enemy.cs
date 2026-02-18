using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Base Settings")]
    public float moveSpeed = 2f;
    public float maxHealth = 100f; 
    public int xpDrop = 20;     
    public int contactDamage = 10;

    protected float currentHealth;
    protected Transform player;
    protected Rigidbody2D rb;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    protected virtual void Update()
    {
        if (player == null) return;
        Move();
    }

    protected virtual void Move()
    {
        // Default behavior: Simple follow (for Basic Enemies)
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        // Optional: Flash sprite red, knockback, etc.
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (ExperienceManager.Instance != null)
        {
            ExperienceManager.Instance.AddXP(xpDrop);
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(xpDrop); 
        }
        
        Destroy(gameObject);
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(contactDamage);
            }
            
            // Default: Destroy on impact (Kamikaze)
            // Override in Tank to NOT destroy
            HandlePlayerImpact(); 
        }
    }

    protected virtual void HandlePlayerImpact()
    {
        Destroy(gameObject);
    }
}