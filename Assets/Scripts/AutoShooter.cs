using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    public GameObject bulletPrefab; // Mermi prefabı buraya gelecek
    public float fireRate = 0.5f;   // Saniyede kaç mermi
    public float bulletSpeed = 10f; // Mermi hızı
    public float range = 8f;        // Menzil
public int damageBonus = 0;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireRate)
        {
            Shoot();
            timer = 0; // Sayacı sıfırla
        }
    }

    void Shoot()
    {
        // Sahnedeki tüm düşmanları bul
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        
        GameObject closestEnemy = null;
        float minDistance = range; // Sadece menzil içindekilere bak

        // En yakınını hesapla
        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemy;
            }
        }

        // Eğer menzilde düşman varsa ateş et
        if (closestEnemy != null)
        {
            // Mermiyi oluştur
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Bullet b = bullet.GetComponent<Bullet>();b.damage = b.damage + damageBonus;
            // Düşmana doğru yönü bul
            Vector2 direction = (closestEnemy.transform.position - transform.position).normalized;
            
            // Mermiye hız ver
            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed;
        }
    }
}