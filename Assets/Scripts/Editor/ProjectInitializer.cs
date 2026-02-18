#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class ProjectInitializer : EditorWindow
{
    [MenuItem("DebtRunner/Initialize Project 🚀")]
    public static void Initialize()
    {
        Debug.Log("🚀 Starting Project Initialization...");

        // 1. Create Directories
        CreateDirectories();

        // 2. Setup Scene Objects
        SetupScene();

        // 3. Create Example Assets
        CreateExampleAssets();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("✅ Project Initialization Complete! Go make a game.");
    }

    private static void CreateDirectories()
    {
        string[] folders = new string[]
        {
            "Assets/Data",
            "Assets/Data/Upgrades",
            "Assets/Data/LootTables",
            "Assets/Data/Enemies",
            "Assets/Prefabs",
            "Assets/Scripts/Editor" // Self reference
        };

        foreach (var folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                // Create folder logic (recursively if needed, but simple linear list for now)
                // AssetDatabase.CreateFolder requires parent path. 
                // Let's use System.IO for ease then Refresh
                string fullPath = Path.Combine(Application.dataPath, folder.Replace("Assets/", ""));
                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                    Debug.Log($"Created Directory: {folder}");
                }
            }
        }
        AssetDatabase.Refresh();
    }

    private static void SetupScene()
    {
        // GameManager
        if (FindFirstObjectByType<GameManager>() == null)
        {
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
            Debug.Log("Created GameManager");
        }

        // ExperienceManager
        if (FindFirstObjectByType<ExperienceManager>() == null)
        {
            GameObject go = new GameObject("ExperienceManager");
            go.AddComponent<ExperienceManager>();
            Debug.Log("Created ExperienceManager");
        }
        
        // SlotMachine Manager/UI Holder
        if (FindFirstObjectByType<SlotMachineUI>() == null)
        {
             // Usually this needs a Canvas, but let's just make the manager
             GameObject go = new GameObject("SlotMachineManager");
             go.AddComponent<SlotMachineUI>();
             Debug.Log("Created SlotMachineManager (Needs UI wiring!)");
        }

        // Player (Simplified)
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            GameObject go = new GameObject("Player_Hero");
            go.tag = "Player";
            go.AddComponent<CharacterStats>();
            go.AddComponent<PlayerHealth>();
            go.AddComponent<PlayerController>();
            go.AddComponent<AutoShooter>();
            
            // Add BoxCollider2D and RB2D
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 2f;
            rb.freezeRotation = true;
            go.AddComponent<BoxCollider2D>();
            
            Debug.Log("Created Player Object");
        }
    }

    private static void CreateExampleAssets()
    {
        // Only create if they don't exist to avoid overwriting changes
        
        // 1. Heavy Bullets
        CreateUpgrade("Heavy Bullets", "Damage", 5f, StatModType.Flat, "Assets/Data/Upgrades/HeavyBullets.asset", "Heavy AF rounds.");
        
        // 2. Machine Gun
        CreateUpgrade("Machine Gun", "FireRate", 0.2f, StatModType.PercentAdd, "Assets/Data/Upgrades/MachineGun.asset", "Brrrrt.");

        // 3. Loot Table
        string lootTablePath = "Assets/Data/LootTables/DefaultLootTable.asset";
        UpgradeLootTableSO lootTable = AssetDatabase.LoadAssetAtPath<UpgradeLootTableSO>(lootTablePath);
        if (lootTable == null)
        {
             lootTable = ScriptableObject.CreateInstance<UpgradeLootTableSO>();
             lootTable.availableUpgrades = new System.Collections.Generic.List<StatUpgradeSO>();
             
             // Add created upgrades
             lootTable.availableUpgrades.Add(AssetDatabase.LoadAssetAtPath<StatUpgradeSO>("Assets/Data/Upgrades/HeavyBullets.asset"));
             lootTable.availableUpgrades.Add(AssetDatabase.LoadAssetAtPath<StatUpgradeSO>("Assets/Data/Upgrades/MachineGun.asset"));
             
             AssetDatabase.CreateAsset(lootTable, lootTablePath);
             Debug.Log("Created Default Loot Table");
        }
    }

    private static void CreateUpgrade(string name, string statName, float value, StatModType type, string path, string desc)
    {
        if (AssetDatabase.LoadAssetAtPath<SimpleStatUpgradeSO>(path) == null)
        {
            SimpleStatUpgradeSO asset = ScriptableObject.CreateInstance<SimpleStatUpgradeSO>();
            asset.upgradeName = name;
            asset.targetStatName = statName;
            asset.value = value;
            asset.modType = type;
            asset.description = desc;
            
            AssetDatabase.CreateAsset(asset, path);
            Debug.Log($"Created Asset: {name}");
        }
    }
}
#endif
