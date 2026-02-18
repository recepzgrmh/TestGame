using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class SlotMachineUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject slotPanel;
    public TextMeshProUGUI[] slotTexts; 
    
    [Header("Gambling UI")]
    public TextMeshProUGUI rerollButtonText;
    public TextMeshProUGUI devilsDealButtonText;

    [Header("Loot Configuration")]
    public UpgradeLootTableSO lootTable; 
    
    private List<StatUpgradeSO> currentOptions = new List<StatUpgradeSO>();

    void Start()
    {
        if(slotPanel != null) slotPanel.SetActive(false);
        GameManager.Instance.OnStateChanged += HandleStateChanged;
    }

    void OnDestroy()
    {
        if(GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(GameState newState)
    {
        if (newState == GameState.SlotSpinning)
        {
            SpinSlots();
        }
        else
        {
            if (slotPanel != null) slotPanel.SetActive(false);
        }
    }

    void SpinSlots()
    {
        if (slotPanel != null) slotPanel.SetActive(true);
        currentOptions.Clear();
        UpdateGamblingUI();

        for (int i = 0; i < 3; i++)
        {
             if(lootTable == null)
             {
                 if(slotTexts.Length > i) slotTexts[i].text = "No Loot Table!";
                 continue;
             }

             StatUpgradeSO pick = lootTable.GetRandomUpgrade();
             
             if (pick != null)
             {
                 currentOptions.Add(pick);
                 if(slotTexts.Length > i && slotTexts[i] != null)
                 {
                     slotTexts[i].text = $"{pick.upgradeName}\n<size=70%>{pick.description}</size>";
                 }
             }
        }
    }

    void UpdateGamblingUI()
    {
        if(rerollButtonText != null)
            rerollButtonText.text = $"Reroll (${GameManager.Instance.GetCurrentRerollCost()}) [R]";
            
        if(devilsDealButtonText != null)
            devilsDealButtonText.text = "Devil's Deal (-50% HP) [F]";
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState == GameState.SlotSpinning)
        {
            // Selection Config
            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectUpgrade(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectUpgrade(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SelectUpgrade(2);

            // Gambling Config
            if (Input.GetKeyDown(KeyCode.R)) TryReroll();
            if (Input.GetKeyDown(KeyCode.F)) TryDevilsDeal();
        }
    }

    public void TryReroll()
    {
        if (GameManager.Instance.TryReroll())
        {
            Debug.Log("Reroll Successful! Spinning again...");
            SpinSlots(); // Spin again with new cost
        }
        else
        {
            Debug.Log("Not enough Cash to Reroll!");
            // TODO: Play "Error" sound or shake UI
        }
    }

    public void TryDevilsDeal()
    {
        // Pay 50% Current Health to get a Guaranteed High Tier Item (Simulation)
        var playerHealth = FindFirstObjectByType<PlayerHealth>();
        
        if (playerHealth != null && playerHealth.currentHealth > 10) // Min health safety
        {
            float healthCost = playerHealth.currentHealth * 0.5f;
            playerHealth.currentHealth -= healthCost; // Direct manipulation for mechanics
            Debug.Log($"Devil's Deal Accepted! Sacrificed {healthCost} Health.");
            
            // Logic: Give a "Legendary" item options or just buff the current options?
            // For MVP: Re-spin but maybe force higher tier? 
            // Let's just Re-spin for now to keep it simple, but free of Gold cost.
            SpinSlots(); 
        }
        else
        {
            Debug.Log("Not enough blood to pay the Devil.");
        }
    }

    void SelectUpgrade(int index)
    {
        if (index < 0 || index >= currentOptions.Count) return;

        StatUpgradeSO selectedUpgrade = currentOptions[index];
        ApplyUpgradeToPlayer(selectedUpgrade);

        GameManager.Instance.ChangeState(GameState.Playing);
    }

    void ApplyUpgradeToPlayer(StatUpgradeSO upgrade)
    {
        var player = FindFirstObjectByType<CharacterStats>();
        if (player != null)
        {
            upgrade.Apply(player);
        }
    }
}
