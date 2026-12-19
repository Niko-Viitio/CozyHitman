# Weapon draw/hide

## Controls and behaviour

- Player/ToggleWeapon is bound to Q.
- Concealable weapons are hidden whenever they are selected.
- Q draws the selected concealable weapon or hides it again.
- Switching away and selecting the weapon again conceals it.
- Selecting the already selected slot does not change draw state.
- Non-concealable weapons remain drawn while selected.
- Hidden weapons cannot attack or reload.
- Hiding stops attacking and interrupts reloading.

## Implementation

- InputHandler raises ToggleWeaponRequested.
- PlayerController forwards the request to the selected weapon.
- InventoryItemWeapon stores IsDrawn and exposes DrawStateChanged.
- PlayerInventory conceals eligible weapons when selection changes.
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

TestPistol uses CanBeHidden enabled and NoiseRadius set to 10 metres.

KillMethod, NoiseRadius and Price are configuration fields.
This feature does not connect them to NPC hearing, kill classification
logic or shop pricing.

## Manual testing

In Sandbox_Julia:

1. Pick up and select TestPistol with CanBeHidden enabled.
   Its held model must be hidden; attack and reload must be blocked.
2. Press Q: the model appears; reload with R and attack with left mouse.
3. Press Q again: the model disappears and weapon use stops.
4. Draw the pistol, switch to another slot and return.
   The pistol must be hidden until Q is pressed.
5. Hold Q: the state changes only once per press.
6. Hide the pistol during an attack or reload.
   The attack or reload must stop.
7. Restart with CanBeHidden disabled.
   The selected pistol must remain drawn when Q is pressed.
8. Restore CanBeHidden after testing.
9. Check that Q still works after closing the shop and exiting a vehicle.
10. Verify E interactions, F vehicle entry/exit and X seat switching.
11. Confirm there are no red errors in the Console.