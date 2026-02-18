using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "DebtRunner/Loot Table")]
public class UpgradeLootTableSO : ScriptableObject
{
    public List<StatUpgradeSO> availableUpgrades;

    public StatUpgradeSO GetRandomUpgrade()
    {
        if (availableUpgrades == null || availableUpgrades.Count == 0) return null;
        return availableUpgrades[Random.Range(0, availableUpgrades.Count)];
    }

    // Future expansion: Weighted Randomness based on 'tier'
}
