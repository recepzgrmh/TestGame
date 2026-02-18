# Verification Walkthrough: Debt Runner Implementation

**Created:** 2026-02-19
**Status:** Ready to Verification

I have implemented the core systems for **Debt Runner**. Since I cannot interact with the Unity Editor directly, you will need to wire up the components.

## 1. Setup Player

1.  Select your **Player** GameObject.
2.  **Add Component:** `CharacterStats`.
    *   Defaults are set, but you can tweak `Base Move Speed` or `Base Damage` here.
3.  **Add Component:** `PlayerHealth`.
    *   It will automatically find `CharacterStats`.
4.  **Update `PlayerController`**:
    *   Ensure `Ground Check` transform is assigned (create an empty child object at the feet).
    *   Set `Ground Layer` to your ground layer.
    *   **RigidBody2D**: Set `Gravity Scale` to `2` (or adjust for feel). Freeze Rotation Z.
5.  **Update `AutoShooter`**:
    *   Assign the `Fire Point` transform (gun tip).
    *   Ensure `Bullet Prefab` is assigned.

## 2. Setup Managers

1.  **GameManager**:
    *   Ensure the `GameManager` object has the new script.
    *   Assign UI references: `Money Text`, `Debt Text`, `Paid Text`.
    *   **Revive Panel**: Assign the Panel object (create one with a Text for Cost and a Button for "Yes").
    *   **Revive Cost Text**: Assign the text that shows how much debt increases.
2.  **ExperienceManager**:
    *   Create an empty GameObject named `ExperienceManager`.
    *   Add `ExperienceManager` script.
3.  **SlotMachineUI**:
    *   Create a UI Panel for the Slot Machine.
    *   Add `SlotMachineUI` script to a manager or the panel itself.
    *   Assign `Slot Panel` (the parent object to show/hide).
    *   Assign `Slot Texts` (Array of 3 TextMeshProUGUI objects).
    *   **Configure Upgrades**: In the Inspector, expand `Potential Upgrades` and add items:
        *   **Element 0**: Name="Heavy Bullets", StatName="Damage", Value=5, Type=Flat
        *   **Element 1**: Name="Machine Gun", StatName="FireRate", Value=0.2, Type=PercentAdd
        *   **Element 2**: Name="Speed Demon", StatName="MoveSpeed", Value=1, Type=Flat

## 3. Verify Mechanics

1.  **Play the Game**.
2.  **Kill Enemies**: Verify "CASH" goes up and XP bar fills (internally).
3.  **Level Up**: Verify `SlotMachineUI` appears and game enters "Spinning" state.
4.  **Select Upgrade**: Press `1`, `2`, or `3`. Verify the UI closes and you get stronger (e.g. shoot faster).
5.  **Die**: Verify `PlayerHealth` triggers `GameManager`.
6.  **Revive**: Click "Confirm" (or call `ConfirmRevive` via button). Verify **DEBT** increases by 10% interest.
7.  **Pay Debt**: If you have enough Cash, debt decreases on Restart.

## Files Modified/Created
*   `Assets/Scripts/Stats/Stat.cs`, `StatModifier.cs`, `CharacterStats.cs` (New)
*   `Assets/Scripts/GameManager.cs` (Refactored)
*   `Assets/Scripts/PlayerHealth.cs`, `PlayerController.cs`, `AutoShooter.cs` (Refactored)
*   `Assets/Scripts/ExperienceManager.cs`, `SlotMachineUI.cs`, `Enemy.cs`, `Bullet.cs` (New/Updated)
