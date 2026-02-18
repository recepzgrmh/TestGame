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
        if(slotPanel != null) slotPanel.SetActive(false); // Başta kapalı olsun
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
        if(tokenSlider != null)
        {
            tokenSlider.value = currentXp;
            tokenSlider.maxValue = maxXp;
        }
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
        if(slotPanel != null) slotPanel.SetActive(true);

        // Şimdilik Rastgele Seçenekler Sunalım
        if(option1Text != null) option1Text.text = "Hasar Artır (+10)";
        if(option2Text != null) option2Text.text = "Hızlan (+1)";
        if(option3Text != null) option3Text.text = "Can Yenile / Artır (+20)";
    }

    // Butonlara tıklanınca çalışacak fonksiyonlar
    public void SelectUpgrade(int optionID)
    {
        // Player'ı bul ve Stats komponentini al
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        CharacterStats stats = null;
        PlayerHealth health = null;

        if (player != null)
        {
            stats = player.GetComponent<CharacterStats>();
            health = player.GetComponent<PlayerHealth>();
        }

        if (stats == null)
        {
            Debug.LogError("Player'da CharacterStats bulunamadı!");
            CloseSlotMachine();
            return;
        }

        switch (optionID)
        {
            case 1: // Hasar
                // Eski: FindObjectOfType<Bullet>().damage += 10;
                // Yeni: StatModifier ekle
                stats.ApplyUpgrade(new StatModifier(10f, StatModType.Flat, this), "Damage");
                Debug.Log("Hasar Artırıldı!");
                break;

            case 2: // Hız
                // Eski: player.GetComponent<PlayerController>().moveSpeed += 1f;
                // Yeni: StatModifier ekle
                stats.ApplyUpgrade(new StatModifier(1f, StatModType.Flat, this), "MoveSpeed");
                Debug.Log("Hız Artırıldı!");
                break;

            case 3: // Can
                // Eski: health.currentHealth += 20; ...
                // Yeni: Hem MaxHealth artır (Stat) hem de iyileştir (Logic)
                stats.ApplyUpgrade(new StatModifier(20f, StatModType.Flat, this), "MaxHealth");
                
                if (health != null)
                {
                    health.Heal(20); // PlayerHealth.cs içinde Heal metodu olması lazım, yoksa manuel artır
                    // Eğer Heal yoksa:
                    // health.currentHealth += 20;
                    // if(health.currentHealth > stats.MaxHealth.Value) health.currentHealth = stats.MaxHealth.Value;
                }
                Debug.Log("Can Artırıldı!");
                break;
        }

        CloseSlotMachine();
    }

    void CloseSlotMachine()
    {
        if(slotPanel != null) slotPanel.SetActive(false);
        Time.timeScale = 1; // OYUNU DEVAM ETTİR
    }
}