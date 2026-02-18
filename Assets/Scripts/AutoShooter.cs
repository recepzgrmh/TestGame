using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint; // Assign in Inspector (child object)

    private CharacterStats stats;
    private float timer;

    [Header("Optimization")]
    public float targetCheckInterval = 0.2f; // Don't check every frame
    private float targetCheckTimer;
    private Transform currentTarget;

    void Start()
    {
        stats = GetComponent<CharacterStats>();
        if(firePoint == null) firePoint = transform; // Fallback
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        float fireRate = (stats != null) ? stats.FireRate.Value : 1f;

        timer += Time.deltaTime;
        if (timer >= (1f / fireRate)) // Convert Rate (shots/sec) to Interval (sec/shot)
        {
            FindTarget(); // Check before shooting
            if (currentTarget != null)
            {
                Shoot(currentTarget);
                timer = 0;
            }
        }
    }

    void FindTarget()
    {
        // Simple overlap check instead of FindGameObjectsWithTag
        // Assumes enemies are on "Enemy" Layer or have colliders
        float range = 10f; // Could be a stat too!
        
        // Find closest
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, range);
        float minDst = float.MaxValue;
        Transform closest = null;

        foreach (var hit in hitColliders)
        {
            if (hit.CompareTag("Enemy"))
            {
                float dst = Vector2.Distance(transform.position, hit.transform.position);
                if (dst < minDst)
                {
                    minDst = dst;
                    closest = hit.transform;
                }
            }
        }
        
        currentTarget = closest;
    }

    void Shoot(Transform target)
    {
        if (bulletPrefab == null) return;

        // Spread logic could go here too (Multishot)

        GameObject bulletStart = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet b = bulletStart.GetComponent<Bullet>();
        
        if (b != null && stats != null)
        {
            b.damage = Mathf.RoundToInt(stats.Damage.Value);
            
            if (Random.value < stats.CritChance.Value)
            {
                b.damage = Mathf.RoundToInt(b.damage * stats.CritDamage.Value);
                // Maybe change color or size for crit?
                bulletStart.transform.localScale *= 1.5f; 
            }
        }

        Vector2 direction = (target.position - firePoint.position).normalized;
        
        Rigidbody2D rb = bulletStart.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * 10f; // Bullet Speed could be a stat too
        }

        // Optional: Destroy after time
        Destroy(bulletStart, 3f);
    }
}