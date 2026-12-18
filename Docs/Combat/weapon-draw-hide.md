# Weapon draw/hide

## Controls and behaviour

- Player/ToggleWeapon is bound to Q.
- Weapons start drawn.
- Q toggles drawn/hidden state for concealable weapons.
- Non-concealable weapons remain drawn while selected.
- Hidden weapons cannot attack or reload.
- Hiding stops attacking and interrupts reloading.
- Draw state is preserved when switching inventory slots.

## Implementation

- InputHandler raises ToggleWeaponRequested.
- PlayerController forwards the request to the selected weapon.
- InventoryItemWeapon stores IsDrawn and exposes DrawStateChanged.
- HeldItemDisplay updates the held model when draw state changes.

## Visibility API

Other systems can read PlayerInventory.IsWeaponVisible and
subscribe to WeaponVisibilityChanged.

True means the selected item is a drawn weapon.
False means it is hidden, the slot is empty, or a non-weapon
item is selected. This is logical state, not a camera visibility check.

Listeners should read the current value when subscribing.
The event fires only when the visibility value changes.

## Weapon data

SOInventoryItemWeapon exposes:

- KillMethod: kill classification.
- NoiseRadius: hearing radius in metres; zero means silent.
- CanBeHidden: whether Q can conceal the weapon.
- Price: purchase price.
- DisplayName: inherited from SOInventoryItem.

KillMethod, NoiseRadius and Price are data fields only in this
change. NPC hearing, kill classification logic and shop payments
are not connected yet.

## Manual testing

In Sandbox_Julia:

1. Pick up and select the test pistol with CanBeHidden enabled.
2. Press Q: the model disappears; attack and reload are blocked.
3. Press Q again: the model returns; reload and attack work.
4. Hide the pistol, switch slots and return: it remains hidden.
5. Hold Q: the state changes only once per press.
6. Restart with CanBeHidden disabled: Q cannot hide the pistol.
7. Check Q after closing the shop and after exiting a vehicle.