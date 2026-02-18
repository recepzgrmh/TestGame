using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public enum GameState
{
    Menu,
    Playing,
    SlotSpinning,
    RevivePrompt,
    GameOver,
    Victory
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Debt Mechanics")]
    public static long TotalDebt = 10000000;
    public static long PaidDebt = 0;
    public static int CurrentRunIndex = 1;
    public const float DebtInterestRate = 0.10f; 

    // Session State
    public GameState CurrentState { get; private set; }
    public long CurrentRunMoney = 0; // "CASH"
    
    [Header("Gambling Mechanics")]
    public int baseRerollCost = 100;
    public float rerollCostMultiplier = 2f;
    private int currentRerollCost;

    [Header("UI References")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI debtText;
    public TextMeshProUGUI paidText;
    public GameObject revivePanel;
    public TextMeshProUGUI reviveCostText;

    public event Action<GameState> OnStateChanged;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        currentRerollCost = baseRerollCost;
        ChangeState(GameState.Playing);
    }

    void Start()
    {
        UpdateUI();
        if(revivePanel != null) revivePanel.SetActive(false);
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
        
        if (newState == GameState.SlotSpinning)
        {
             // Reset reroll cost on new spin? 
             // Samus says: "Exponential increase". Let's reset per run or per level? 
             // Usually per "Shop Visit". Let's reset per Level Up for fairness, but high multiplier.
             currentRerollCost = baseRerollCost;
        }
        else if (newState == GameState.RevivePrompt)
        {
             Time.timeScale = 0;
        }
        else
        {
             Time.timeScale = 1;
        }
    }

    public void AddMoney(int amount)
    {
        CurrentRunMoney += amount;
        UpdateUI();
    }
    
    public bool TrySpendMoney(int amount)
    {
        if (CurrentRunMoney >= amount)
        {
            CurrentRunMoney -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    // Reroll Logic
    public int GetCurrentRerollCost() => currentRerollCost;

    public bool TryReroll()
    {
        if (TrySpendMoney(currentRerollCost))
        {
            // Increase cost for next time
            currentRerollCost = Mathf.CeilToInt(currentRerollCost * rerollCostMultiplier);
            return true;
        }
        return false;
    }

    public void PlayerDied()
    {
        ChangeState(GameState.RevivePrompt);
        long reviveCost = (long)(TotalDebt * DebtInterestRate);
        
        if (revivePanel != null)
        {
            revivePanel.SetActive(true);
            if(reviveCostText != null) 
                reviveCostText.text = $"Charge ${reviveCost:N0} to Debt?";
        }
        else
        {
            PayDebtAndRestart();
        }
    }

    public void ConfirmRevive()
    {
        long interest = (long)(TotalDebt * DebtInterestRate);
        TotalDebt += interest;
        
        if (revivePanel != null) revivePanel.SetActive(false);
        
        var playerWithStats = FindFirstObjectByType<PlayerHealth>();
        if(playerWithStats != null) playerWithStats.HealFull();
        
        ChangeState(GameState.Playing);
        UpdateUI();
    }

    public void PayDebtAndRestart()
    {
        TotalDebt -= CurrentRunMoney;
        PaidDebt += CurrentRunMoney;
        
        if (TotalDebt <= 0)
        {
            ChangeState(GameState.Victory);
            Debug.Log("DEBT PAID!");
            TotalDebt = 0;
        }

        CurrentRunMoney = 0;
        CurrentRunIndex++;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = $"CASH: ${CurrentRunMoney:N0}";
        if (debtText != null) debtText.text = $"DEBT: ${TotalDebt:N0}";
        if (paidText != null) paidText.text = $"PAID: ${PaidDebt:N0}";
    }
}