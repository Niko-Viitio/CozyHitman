# Inventory system

## Overview

The player inventory contains five slots.
Each slot holds one runtime item or is empty.

Item assets store shared configuration. Runtime items represent
individual inventory entries and, for weapons, their current state.

## Main classes

### PlayerInventory

Stores items and the selected slot.

Properties:
- SlotCount: number of slots.
- SelectedSlotIndex: selected slot, or -1 when none is selected.
- SelectedItem: item in the selected slot, or null.
- IsWeaponVisible: whether the selected item is a drawn weapon.

Methods:
- GetItem(index): returns an item, or null for an invalid/empty slot.
- TryAddItem(item): adds an item to the first empty slot.
- SelectSlot(index): selects a valid slot, including an empty one.
- TryRemoveItem(index): removes an item from a slot.

Events:
- InventoryChanged: slot contents changed.
- SelectedItemChanged: selection or the selected item changed.
- WeaponVisibilityChanged: selected weapon visibility changed.

### SOInventoryItem

ScriptableObject containing shared item data:

- DisplayName
- Icon
- HeldItemPrefab

### InventoryItem

Runtime item created from an SOInventoryItem.
Exposes its display name, icon and held-item prefab.

### SOInventoryItemWeapon

Extends SOInventoryItem with weapon configuration:

- AttackVariant
- ReloadTime
- CooldownTime
- ClipSize
- MaxAttacksSinceStartedAttacking
- KillMethod
- NoiseRadius
- CanBeHidden
- Price

### InventoryItemWeapon

Extends InventoryItem with runtime weapon state:

- Attack state and cooldown.
- Loaded ammunition and reload progress.
- Drawn/hidden state.
- AttackPerformed and DrawStateChanged events.

OnDisarmed stops attacking and interrupts reloading.

### InventoryInput

Selects slots using number keys 1–5.
Slot input is ignored while Time.timeScale is zero.

### HeldItemDisplay

Creates the selected item's HeldItemPrefab at the attachment point.
Clears the previous model when selection changes.
For weapons, updates model visibility through DrawStateChanged.

## Initialization

PlayerInventory creates runtime items from its starting inventory
assets during Awake.

Weapon assets create InventoryItemWeapon instances.
Other item assets create InventoryItem instances.

Keep the starting inventory array at five entries to match
the slot capacity.

## Adding items

TryAddItem returns false when the item is null or all slots are full.

When no slot is selected, the first added item is selected
automatically. Otherwise, the current selection is preserved.

The caller handles pickup feedback and removal of the world object
after a successful addition.

## Selecting and removing items

Selecting another slot stops the previous weapon's attack and reload.

Selecting an empty slot is allowed and clears the held model.

Removing a weapon stops its use before removing it.
Removing the selected item leaves that slot selected but empty.

## Weapon visibility

Concealable weapons are hidden whenever selected.
Press Q to draw them. Non-concealable weapons remain drawn while selected.
Selecting the already selected slot does not change draw state.

PlayerInventory.IsWeaponVisible describes the selected weapon's
logical drawn state, not whether a camera can see its model.

Listeners should read the current value when subscribing, then
handle WeaponVisibilityChanged for subsequent changes.

See [Weapon draw/hide](Combat/weapon-draw-hide.md) for Q controls,
visibility behaviour and weapon data details.

## Scene setup

- Add PlayerInventory and InventoryInput to the inventory object.
- Assign starting item assets if needed.
- Assign the inventory and attachment point to HeldItemDisplay.
- Assign the same inventory to systems that use its selection.
- Configure item icons and held-item prefabs on the item assets.

PlayerController handles use of the selected weapon.
InputHandler reads attack, reload and toggle-weapon Input Actions.

## Current limitations

- Capacity is fixed at five slots.
- Items do not stack.
- Inventory contents are not saved between sessions.
- TryAddItem does not enforce a one-weapon ownership limit.
- Shop payments and weapon replacement are outside this document.

## Manual testing

1. Select slots using keys 1–5, including an empty slot.
2. Add an item and check its slot, icon and held model.
3. Fill all slots and confirm another item cannot be added.
4. Switch away from an attacking or reloading weapon.
5. Remove the selected item and check that its model clears.
6. Verify weapon draw/hide using the linked test instructions.