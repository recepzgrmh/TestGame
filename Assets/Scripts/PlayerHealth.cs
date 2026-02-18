using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private CharacterStats stats;
    public float currentHealth;

    void Start()
    {
        stats = GetComponent<CharacterStats>();
        if (stats != null)
        {
            currentHealth = stats.MaxHealth.Value;
        }
        else
        {
            currentHealth = 100; // Fallback
        }
    }

    public void TakeDamage(float damage)
    {
        // Simple defense calculation: Damage - Defense
        float defense = (stats != null) ? stats.Defense.Value : 0;
        float actualDamage = Mathf.Max(1, damage - defense);

        currentHealth -= actualDamage;
        Debug.Log($"Canın yandı! Hasar: {actualDamage}, Kalan Can: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void HealFull()
    {
        if (stats != null)
        {
            currentHealth = stats.MaxHealth.Value;
        }
        else
        {
            currentHealth = 100;
        }
        Debug.Log("Player Healed Full!");
    }

    public void Heal(float amount)
    {
        if (stats != null)
        {
            float maxHealth = stats.MaxHealth.Value;
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        }
        else
        {
            currentHealth = Mathf.Min(currentHealth + amount, 100f);
        }
        Debug.Log($"Player Healed {amount}. Current HP: {currentHealth}");
    }

    void Die()
    {
        Debug.Log("ÖLDÜN! Borç ödeniyor...");
        // Use GameManager's new flow
        GameManager.Instance.PlayerDied();
        
        // Disable player control but don't destroy, so we can revive
        gameObject.SetActive(false); 
        
        // Note: GameManager will need to re-enable gameObject on Revive
    }
}