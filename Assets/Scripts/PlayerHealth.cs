using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Canın yandı! Kalan Can: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("ÖLDÜN! Borç ödeniyor...");
        // GameManager'a haber ver, borcu kessin ve oyunu yeniden başlatsın
        GameManager.Instance.PayDebtAndRestart();
        
        // Player'ı yok et (sahneden kaldır)
        Destroy(gameObject);
    }
}