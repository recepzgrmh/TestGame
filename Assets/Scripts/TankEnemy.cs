using UnityEngine;
using System.Collections;

public class TankEnemy : Enemy
{
    public enum TankState { Idle, Charging, Cooldown }

    [Header("Tank Settings")]
    public float chargeSpeedMultiplier = 3f;
    public float chargeDuration = 2f;
    public float cooldownDuration = 2f;
    public Color chargeColor = Color.red;
    
    private TankState state = TankState.Idle;
    private float timer;
    private Color originalColor;
    private SpriteRenderer sr;
    private Vector2 chargeDirection;

    protected override void Start()
    {
        base.Start();
        sr = GetComponentInChildren<SpriteRenderer>();
        if(sr != null) originalColor = sr.color;
        
        // Tanks are beefy
        maxHealth *= 5;
        currentHealth = maxHealth;
        moveSpeed *= 0.5f; // Slower normally
    }

    protected override void Move()
    {
        if (player == null) return;

        switch (state)
        {
            case TankState.Idle:
                // Slowly follow player
                transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
                
                timer += Time.deltaTime;
                if (timer > 3f) // Charge every 3 seconds
                {
                    PrepareCharge();
                }
                break;

            case TankState.Charging:
                // Move fast in straight line
                if(rb != null)
                {
                    rb.linearVelocity = chargeDirection * (moveSpeed * chargeSpeedMultiplier);
                }
                else
                {
                    transform.Translate(chargeDirection * (moveSpeed * chargeSpeedMultiplier) * Time.deltaTime);
                }
                
                timer += Time.deltaTime;
                if (timer > chargeDuration)
                {
                    EndCharge();
                }
                break;

            case TankState.Cooldown:
                // Provide opening for player
                rb.linearVelocity = Vector2.zero;
                
                timer += Time.deltaTime;
                if (timer > cooldownDuration)
                {
                    state = TankState.Idle;
                    timer = 0;
                    if(sr != null) sr.color = originalColor;
                }
                break;
        }
    }

    void PrepareCharge()
    {
         state = TankState.Charging;
         timer = 0;
         chargeDirection = (player.position - transform.position).normalized;
         if(sr != null) sr.color = chargeColor; // Visual Cue
         Debug.Log("Tank Charging!");
    }

    void EndCharge()
    {
        state = TankState.Cooldown;
        timer = 0;
        if(sr != null) sr.color = Color.gray; // Tired
    }

    // Override: Tanks don't die on impact, they just hurt you and keep going
    protected override void HandlePlayerImpact()
    {
        // Don't Destroy(gameObject)
        // Just knock/push player maybe?
        Debug.Log("Tank hit player!");
        
        // Optional: End charge if hitting player
        if(state == TankState.Charging) EndCharge();
    }
}
