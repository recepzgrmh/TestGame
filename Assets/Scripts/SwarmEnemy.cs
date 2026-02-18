using UnityEngine;

public class SwarmEnemy : Enemy
{
    [Header("Swarm Settings")]
    public float separationRadius = 1.5f;
    public float separationForce = 5f;

    protected override void Move()
    {
        if (player == null) return;

        // 1. Seek Player
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        Vector2 finalMove = directionToPlayer * moveSpeed;

        // 2. Separate from other Swarm members (Boids-lite)
        // Find nearby enemies manually to avoid heavy Physics2D calls every frame? 
        // Or just use a simple overlap check. For 50+ enemies, this might be heavy.
        // Optimization: Only check every few frames or let Physics Engine handle it via Colliders?
        // Indie says: "Ship it". Physics Engine with CircleCollider2D (dynamic) works great for separation if configured right.
        // But let's add a manual push for sharper "Flocking" feel.
        
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector2 separationVector = Vector2.zero;
        int count = 0;

        foreach (var neighbor in neighbors)
        {
            if (neighbor.gameObject != gameObject && neighbor.CompareTag("Enemy"))
            {
                Vector2 diff = transform.position - neighbor.transform.position;
                separationVector += diff.normalized / diff.magnitude; // Weight by distance
                count++;
            }
        }

        if (count > 0)
        {
            separationVector /= count;
            finalMove += separationVector * separationForce;
        }

        // Apply
        // Using rb.velocity is smoother for Swarms than Transform.Translate
        if (rb != null)
        {
             rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, finalMove, Time.deltaTime * 5f);
        }
        else
        {
             transform.Translate(finalMove * Time.deltaTime);
        }
        
        // Face Player
        if (player.position.x > transform.position.x) transform.localScale = new Vector3(1, 1, 1);
        else transform.localScale = new Vector3(-1, 1, 1);
    }
}
