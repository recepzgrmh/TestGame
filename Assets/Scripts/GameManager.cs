using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // --- DEĞİŞİKLİK BURADA ---
    // 'static' yaptık. Artık sahne değişse bile bu sayı hafızada kalır.
    public static long totalDebt = 10000000; 
    public static long paidDebt = 0;
    
    // Para her öldüğünde sıfırlanmalı, o yüzden bu static DEĞİL.
    public long currentMoney = 0; 

    [Header("UI Bağlantıları")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI debtText;
    public TextMeshProUGUI paidText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Sahne başladığında UI'ı son duruma göre güncelle
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = $"PARA: ${currentMoney:N0}";
        // Borç hesaplaması: Toplam Borç - Ödenen
        if (debtText != null) debtText.text = $"BORÇ: ${(totalDebt - paidDebt):N0}";
        if (paidText != null) paidText.text = $"ÖDENEN: ${paidDebt:N0}";
    }

   public void PayDebtAndRestart()
    {
        // 1. Önce kazandığın parayı borçtan DÜŞ (Ödeme yapıldı)
        totalDebt -= currentMoney;
        
        // 2. Şimdi KALAN borca %10 faiz bindir
        long interest = (long)(totalDebt * 0.1f); 
        totalDebt += interest;

        // 3. Yeni oyun için sayaçları sıfırla
        currentMoney = 0;
        paidDebt = 0; // Bunu sıfırlamazsak "Eski oyunda ödediğin" ekranda kalır

        Debug.Log($"Yeni Sezon Başlıyor! Güncel Borç: {totalDebt}");

        // 4. Sahneyi yeniden başlat
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}