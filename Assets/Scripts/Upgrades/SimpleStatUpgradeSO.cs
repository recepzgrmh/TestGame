using UnityEngine;

[CreateAssetMenu(menuName = "DebtRunner/Upgrades/Simple Stat Upgrade")]
public class SimpleStatUpgradeSO : StatUpgradeSO
{
    [Header("Effect")]
    public string targetStatName; // e.g., "Damage", "MoveSpeed"
    public float value;
    public StatModType modType;

    public override void Apply(CharacterStats stats)
    {
        // Create the runtime modifier
        // 'this' is passed as the source, so we can track/remove it later if needed
        StatModifier mod = new StatModifier(value, modType, this);
        
        // Use the helper method we created in CharacterStats
        stats.ApplyUpgrade(mod, targetStatName);
        
        Debug.Log($"Applied Upgrade '{upgradeName}': {targetStatName} {(modType == StatModType.PercentAdd ? "+" : "")}{value}{(modType == StatModType.PercentAdd ? "%" : "")}");
    }
}
