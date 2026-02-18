# Tech-Spec: Debt Runner (Game Loop & Systems)

**Created:** 2026-02-19
**Status:** Ready for Development
**Engine:** Unity 6
**Platform:** PC (Side-View Action Roguelike)

## Overview

### Feature/Mechanic Description
"Debt Runner" is a side-view action roguelike where the player fights to pay off a massive $10,000,000 debt.
*   **Core Loop:** Survive waves -> Kill enemies for coins -> Fill Bar -> Slot Machine spins (Real-time) -> Select Upgrade.
*   **Debt Mechanic:** Death isn't the end. Players can "Charge to Debt" to revive, increasing the total debt and difficulty. The only way to win is to pay it off.
*   **Combat:** WASD Movement (Side-view), Auto-shooting at nearest enemies.

### Gameplay Impact
*   **Pacing:** Fast, frantic. No pausing for level-ups keeps the adrenaline high.
*   **Risk/Reward:** Taking a revival loan keeps the run going but makes the victory condition harder.

### Scope (In/Out)
*   **IN:** Modular Stat System, Slot Machine UI/Logic, Side-view Player Controller, Enemy Spawning, Debt Manager.
*   **OUT:** Complex platforming (jumping puzzles), Multiplayer, Inventory System (drops are immediate stats).

## Context for Development

### Engine Patterns
*   **Composition over Inheritance:** Use components for stats and behaviors.
*   **Observer Pattern:** Events for `OnCoinCollected`, `OnLevelUp`, `OnDebtChanged`.
*   **Object Pooling:** Critical for bullets, enemies, and coins to maintain 60fps+.

### Existing Systems Integration
*   `GameManager.cs`: Needs refactoring to handle the state machine (Playing, SlotSpinning, RevivePrompt).
*   `PlayerController.cs`: Pivot from Top-Down to Side-View physics (Gravity enabled).
*   `AutoShooter.cs`: Logic remains similar but needs 2D side-view targeting adjustments.

### Files to Reference
*   `Assets/Scripts/GameManager.cs` (Debt logic)
*   `Assets/Scripts/PlayerController.cs` (Movement)

### Technical Decisions
*   **Stat System:** `StatModifier` class (Value, Type: Flat/Percent, Source). `CharacterStats` component managing a dictionary of stats.
*   **Slot Machine:** distinct UI layer that does *not* pause `Time.scale`. Input must flow to both Player and UI, or UI interaction must be handled via specific keys/mouse while moving.

## Implementation Plan

### Tasks

#### Phase 1: Core Systems (Stats & Debt)
- [ ] **Create `StatSystem`**: Base classes for `Stat`, `StatModifier`, and `CharacterStats`.
    - Support: MovementSpeed, FireRate, Damage, Luck, Greed (Coin multiplier).
- [ ] **Refactor `GameManager`**: Implement the Debt/Interest loop and "Charge to Debt" revive logic.

#### Phase 2: Slot Machine (The "Level Up")
- [ ] **`ExperienceManager`**: Tracks coins/XP. Triggers "Spin" event when bar fills.
- [ ] **`SlotMachineUI`**:
    - Visuals: 3 distinct columns/reels.
    - Logic: Randomly select 3 upgrades from a `LootTable`.
    - Interaction: Keybinds (1, 2, 3) to select reward instantly while moving.

#### Phase 3: Gameplay Loop (Side-View)
- [ ] **Update `PlayerController`**: Enable Gravity, add Jump (if applicable), ensure tight ground movement.
- [ ] **Update `AutoShooter`**: Ensure targeting works correctly in 2D side-view (checking line of sight/distance).

### Performance Considerations
- **Object Pooling:** Mandatory for the potentially hundreds of coins and bullets.
- **UI Overdraw:** Keep the Slot Machine UI optimized as it overlays active gameplay.

### Acceptance Criteria
- [ ] **Stat Check:** Picking a "+10% Damage" upgrade immediately reflects in bullet damage numbers.
- [ ] **Flow Check:** Slot machine appears, spins, and resolves *without* pausing the game or stopping player movement.
- [ ] **Debt Check:** Reviving increases Total Debt. Paying off debt triggers Win State.

## Additional Context

### Dependencies
- UniTask (optional, for async slot animations) or Coroutines.
- TextMeshPro for crisp UI.

### Testing Strategy
- **Debug Menu:** Buttons to "Add XP", "Kill Player", "Add Debt" to test loops quickly.
- **Stat Inspector:** Custom Editor script to view current runtime stats of the player.
