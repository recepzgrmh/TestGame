using UnityEngine;

public abstract class StatUpgradeSO : ScriptableObject
{
    [Header("Display Info")]
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Meta")]
    public string id; // Unique ID for saving/loading
    public int tier = 1; // Rarity or Tier

    /// <summary>
    /// Applies this upgrade to the target character stats.
    /// </summary>
    public abstract void Apply(CharacterStats stats);
}
