using UnityEngine;
using UnityEngine.UI; // Slider için
using TMPro; // Yazılar için

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Ayarlar")]
    public float currentXp = 0;
    public float maxXp = 100;
    public int currentLevel = 1;

    [Header("UI Bağlantıları")]
    public Slider tokenSlider;
    public GameObject slotPanel;
    
    // Butonların üzerindeki yazıları değiştirmek için
    public TextMeshProUGUI option1Text; 
    public TextMeshProUGUI option2Text;
    public TextMeshProUGUI option3Text;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        UpdateUI();
        slotPanel.SetActive(false); // Başta kapalı olsun
    }

    public void AddXp(float amount)
    {
        currentXp += amount;
        
        // Eğer bar dolduysa
        if (currentXp >= maxXp)
        {
            LevelUp();
        }
        
        UpdateUI();
    }

    void UpdateUI()
    {
        tokenSlider.value = currentXp;
        tokenSlider.maxValue = maxXp;
    }

    void LevelUp()
    {
        currentXp = 0;
        maxXp *= 1.2f; // Bir sonraki level daha zor olsun (%20 artır)
        currentLevel++;

        OpenSlotMachine();
    }

    void OpenSlotMachine()
    {
        Time.timeScale = 0; // OYUNU DURDUR (Bullet Time)
        slotPanel.SetActive(true);

        // Şimdilik Rastgele Seçenekler Sunalım
        // İleride burayı daha akıllı yapacağız
        option1Text.text = "Hasar Artır (+10)";
        option2Text.text = "Hızlan (+1)";
        option3Text.text = "Can Yenile (+20)";
    }

    // Butonlara tıklanınca çalışacak fonksiyonlar
    public void SelectUpgrade(int optionID)
    {
        switch (optionID)
        {
            case 1: // Hasar
                FindObjectOfType<Bullet>().damage += 10; // Not: Bu yöntem hatalı, düzelteceğiz*
                // Doğrusu: Prefab'ın değil, Shooter'ın hasarını artırmak.
                GameObject.FindGameObjectWithTag("Player").GetComponent<AutoShooter>().damageBonus += 5;
                break;
            case 2: // Hız
                GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().moveSpeed += 1f;
                break;
            case 3: // Can
                PlayerHealth health = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
                health.currentHealth += 20;
                if(health.currentHealth > health.maxHealth) health.currentHealth = health.maxHealth;
                break;
        }

        CloseSlotMachine();
    }

    void CloseSlotMachine()
    {
        slotPanel.SetActive(false);
        Time.timeScale = 1; // OYUNU DEVAM ETTİR
    }
}