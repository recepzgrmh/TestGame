# 📋 Debt Runner: Production Checklist

**Created:** 2026-02-19
**Status:** READY FOR UNITY IMPLEMENTATION

This is your step-by-step guide to connecting all the code and systems we built.

---

## ⚡ AUTOMATIC SETUP (New)
I wrote a custom tool to save you 15 minutes of work.

1.  Wait for Unity to compile logic.
2.  Click the new menu item: `DebtRunner -> Initialize Project 🚀`.
3.  **This will automatically:**
    *   Create all `Data/` folders.
    *   Spawn `GameManager`, `ExperienceManager`, and `Player` (if missing).
    *   Create example Upgrades (`Heavy Bullets`, `Machine Gun`) and add them to the Loot Table.

---

## 🛠️ Phase 1: Manual Verification (After Automation)

### 1. Player Setup
*   [ ] Default Player created by tool is bare-bones. **Select it**.
*   [ ] **Refine Components:**
    *   `CharacterStats` -> Check defaults.
    *   `PlayerController` -> Assign **Ground Check** transform (you still need to create this child object).
    *   `AutoShooter` -> Assign **Fire Point** transform.
    *   `Sprite Renderer` -> Assign your sprite.

### 2. Game Managers
*   [ ] **GameManager:**
    *   Select it and **Assign UI Scripts** (Money Text, Revive Panel, etc.) to the inspector slots. The tool can't link scene UI objects automatically.

---

## 🏛️ Phase 2: Data Setup (The Architect's Vision)

*(The tool did most of this! Check `Assets/Data/Upgrades` to see the examples.)*

*   [ ] **Expand:** Duplicate the example upgrades to create more.
    *   *Create "Speed Demon":* MoveSpeed +1.
    *   *Create "Tank Up":* MaxHealth +50.

---

## 🎰 Phase 3: Slot Machine (The Designer's Detail)

### 1. UI Setup
*   [ ] Create a **Panel** (Canvas -> UI -> Panel) named `SlotMachinePanel`.
*   [ ] Add 3 Buttons or Panels inside for the options.
*   [ ] Add `Reroll Button` & `Devil's Deal Button`.

### 2. Wiring
*   [ ] Add `SlotMachineUI` script to the Manager.
*   [ ] **Assign** `DefaultLootTable` (created by tool) to the script.
*   [ ] Link your Buttons and Text objects.

---

## 🤖 Phase 4: Enemy AI (The Solo Dev's Code)

*(Same as before)*

### 1. Swarm (Cards)
*   [ ] Create/Update **Card Enemy Prefab**.
*   [ ] **ADD** `SwarmEnemy.cs`.

### 2. Tank (Dice)
*   [ ] Create/Update **Dice Enemy Prefab**.
*   [ ] **ADD** `TankEnemy.cs`.

---

## 🚀 Final Check
*   [ ] Hit Play.
*   [ ] Verify the `Example Upgrades` appear in the Slot Machine.
*   [ ] Verify **Reroll** and **Devil's Deal** work.

**Go make something awesome.** 🎮
