using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("Offensive Stats")]
    public Stat Damage;
    public Stat FireRate; // Bullets per second
    public Stat CritChance;
    public Stat CritDamage;

    [Header("Defensive Stats")]
    public Stat MaxHealth;
    public Stat Defense;

    [Header("Utility Stats")]
    public Stat MoveSpeed;
    public Stat Luck;
    public Stat Greed; // Coin multiplier

    [Header("Debt Defaults")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float baseMaxHealth = 100f;

    protected virtual void Awake()
    {
        // Initialize Stats with Defaults
        Damage = new Stat(baseDamage);
        FireRate = new Stat(1f); // 1 shot per second
        CritChance = new Stat(0.05f); // 5%
        CritDamage = new Stat(1.5f); // 150%

        MaxHealth = new Stat(baseMaxHealth);
        Defense = new Stat(0f);

        MoveSpeed = new Stat(baseMoveSpeed);
        Luck = new Stat(1f); // Factor
        Greed = new Stat(1f); // Factor
    }

    // Easy access helper for Slot Machine upgrades
    public void ApplyUpgrade(StatModifier mod, string statName)
    {
        switch (statName)
        {
            case "Damage": Damage.AddModifier(mod); break;
            case "FireRate": FireRate.AddModifier(mod); break;
            case "CritChance": CritChance.AddModifier(mod); break;
            case "CritDamage": CritDamage.AddModifier(mod); break;
            case "MaxHealth": MaxHealth.AddModifier(mod); break; // Note: Doesn't heal, just raises cap
            case "Defense": Defense.AddModifier(mod); break;
            case "MoveSpeed": MoveSpeed.AddModifier(mod); break;
            case "Luck": Luck.AddModifier(mod); break;
            case "Greed": Greed.AddModifier(mod); break; 
            default: Debug.LogWarning($"Stat named {statName} not found on {name}"); break;
        }
    }
}
