using UnityEngine;
using System;

public class ExperienceManager : MonoBehaviour
{
    public static ExperienceManager Instance;

    public int Level { get; private set; } = 1;
    public float CurrentXP { get; private set; }
    public float TargetXP { get; private set; } = 100f;

    [Header("XP Scaling")]
    public float xpMultiplier = 1.2f; // Increases target XP by 20% each level

    // Coin = XP in this system
    public event Action<float, float> OnXPGained; // current, target
    public event Action<int> OnLevelUp;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddXP(float amount)
    {
        CurrentXP += amount;
        
        // Also add money to run total
        GameManager.Instance.AddMoney((int)amount);

        if (CurrentXP >= TargetXP)
        {
            LevelUp();
        }

        OnXPGained?.Invoke(CurrentXP, TargetXP);
    }

    void LevelUp()
    {
        CurrentXP -= TargetXP;
        Level++;
        TargetXP *= xpMultiplier;

        OnLevelUp?.Invoke(Level);
        
        // Trigger Slot Machine State
        GameManager.Instance.ChangeState(GameState.SlotSpinning);
        
        Debug.Log($"Level Up! Lv: {Level}. Spinning Slots!");
    }
}
