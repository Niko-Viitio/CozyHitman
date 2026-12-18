# Player Interaction System

## Overview

The basic interaction system detects the nearest collider in front of the
camera and triggers an action when the player presses E.

Objects provide their own prompt and interaction behaviour through
IInteractable.

The system currently includes raycast detection, interaction prompts and
E-key input. Item pickup, inventory integration and equipment are planned
as follow-up work.

## Components

- IInteractable defines InteractionPrompt and Interact().
- PlayerInteractor detects objects and handles E-key input.
- InteractionPromptUI displays the current prompt using TextMesh Pro.
- InteractionTestButton provides a working toggle example.

Interaction scripts are in Assets/_Project/Scripts/Player/Interaction.
The prompt UI script is in Assets/_Project/Scripts/UI.

## Player setup

1. Add PlayerInteractor to the player or camera object.
2. Assign the player's camera to Interaction Camera.
3. Set Interaction Range. The default is 2.5 metres.
4. Set Interaction Mask to include both interactable objects and obstacles.

The ray starts at the camera's near clipping plane and passes through the
centre of the screen.

Only the nearest collider is checked. A wall blocks interaction when its
layer is included in Interaction Mask.

Trigger colliders are ignored.

## Creating an interactable object

Add a collider with Is Trigger disabled. Add a MonoBehaviour that implements
IInteractable to the collider's object or one of its parents.

Example:

```csharp
using UnityEngine;

public class ExampleInteractable : MonoBehaviour, IInteractable
{
    public string InteractionPrompt => "E - Use";

    public void Interact()
    {
        Debug.Log("Object used.", this);
    }
}
```

Keep the component enabled and its GameObject active. Use one
IInteractable implementation per object hierarchy to avoid ambiguity.

InteractionPrompt may change with the object's state. The system refreshes
it every frame and immediately after an interaction.

## Prompt UI setup

1. Create a TextMeshPro UI text object inside a Canvas.
2. Add InteractionPromptUI to an active UI object.
3. Assign PlayerInteractor to its Interactor field.
4. Assign the text component to Prompt Text.

The UI reads CurrentPrompt when enabled and listens to PromptChanged.
The prompt clears when no valid target is detected, interaction is paused
with Time.timeScale = 0, or PlayerInteractor is disabled.

## Input

PlayerInteractor currently reads Keyboard.current.eKey through Unity's
Input System. E is hard-coded in this first version.

The Game view must have keyboard focus when testing in the Unity Editor.

## Testing

A working setup is available in Sandbox_Julia.

- Look at InteractionTestCube and press E to toggle its colour.
- The prompt changes between Turn on and Turn off.
- Move the cube away from the centre of the view to clear the prompt.
- Move it beyond Interaction Range to prevent interaction.
- Enable InteractionBlocker between the camera and the cube to test
  wall blocking.

Use your own sandbox for development and testing.

## Integration

Implement IInteractable on doors, buttons, items or vehicle entry points.
Call the relevant system from Interact().

Interacting components currently receive no player or inventory argument.
Inventory pickup and equipment integration will be added in follow-up work.

## Item pickup and inventory

- Add ItemPickup to a world object with a Collider.
- Assign its InventoryItem asset to the Item field.
- Assign the player's PlayerInventory to the Inventory field
  on PlayerInteractor.
- Connect InteractionPromptUI to PlayerInteractor and its TMP text.

Looking at an item within interaction range shows
"E — Pick up [item name]". Pressing E adds it to the first
free inventory slot and removes the world object only on success.

If the inventory is full, the object stays in the world and
"Inventory is full" appears for two seconds.

Pickup is blocked by distance and intervening colliders.

### Implementing interactable objects

IInteractable is declared in Interaction.cs.
Its interaction method is now:

    void Interact(PlayerInteractor interactor);

Existing implementations must use this signature.
The interactor provides access to Inventory and ShowFeedback().


## Interactable door

InteractableDoor implements IInteractable.
Pressing E toggles the door between open and closed states.
The prompt changes between "E — Open door" and "E — Close door".

The door rotates smoothly around a hinge Transform.
Open Angle and Rotation Speed are configurable.

Prefab hierarchy:
- TestDoor: InteractableDoor component
  - Hinge: pivot at the edge of the door
    - DoorPanel: mesh and non-trigger BoxCollider

Assign Hinge to the component's Hinge field.
Interaction requires aiming at the door panel and respects
PlayerInteractor's range and blocking colliders.

Tested in Sandbox_Julia: opening, closing, prompt updates,
interaction range and wall blocking.

## Held item display

InventoryItem has an optional HeldItemPrefab reference.

HeldItemDisplay listens to PlayerInventory.SelectedItemChanged
and creates the selected item's prefab under an attachment point.
The previous model is removed when the selection changes.

An empty slot, an item without a held prefab, or removal of the
selected item clears the displayed model.

Setup:
- Add HeldItemDisplay to the player's camera.
- Assign PlayerInventory and an attachment Transform.
- Assign held prefabs in the InventoryItem assets.
- Held prefabs should contain visual components only, without
  colliders, rigidbodies or pickup scripts.

Sandbox_Julia includes HeldBottle and HeldBrick placeholder
prefabs for testing. Item use and hand animations are not
implemented in this task.

## Integrated player prefab

PlayerInventoryRig combines the existing Player prefab with
InventoryRoot. The original Player prefab remains unchanged.

Player Camera contains PlayerInteractor, HeldItemDisplay and
HeldItemPoint. Inventory and prompt UI references are stored
within the combined prefab.

Place one PlayerInventoryRig in the scene.
Provide a ground collider and an EventSystem.
Disable or remove any previous player camera to avoid duplicate
cameras and AudioListeners.

The current prefab includes sandbox inventory items and
InventorySandboxTest for testing.

Tested in Sandbox_Julia:
- Player movement and mouse look
- Inventory slot selection and held-model switching
- Item pickup and removal
- Door interaction, range and wall blocking
- Internal references preserved on a fresh prefab instance

## Weapon pickup integration

ItemPickup accepts an SOInventoryItem asset. On interaction, it creates
an InventoryItemWeapon for weapon assets or an InventoryItem for other
items, then attempts to add it to the player's inventory.

Each weapon pickup creates a separate runtime instance with independent
ammo and reload state. Selecting a weapon connects it to the existing
weapon controls: R to reload and the left mouse button to attack.

When the inventory is full, the pickup remains in the world and
"Inventory is full" feedback is displayed temporarily.

### Sandbox_Julia test setup

BottlePickup and two PistolPickup objects provide pickup tests.
World-space icons identify the items; colliders remain enabled for
interaction. The last two starting inventory slots are empty.

Verified manually:
- Ordinary item and weapon pickup.
- Slot selection and weapon reloading/firing.
- Independent ammo for two weapons using the same asset.
- Full-inventory feedback and pickup after freeing a slot.

NPCManager skips automatic spawning when no NPC prefab is assigned,
allowing weapon tests in a scene without configured NPC spawning.

### UniversalTestScene verification

Added two pistol pickups and one bottle pickup near the player.
The last two starting inventory slots are empty on the scene instance.

Verified weapon pickup, reloading, firing and door interaction.

## Vehicle interaction

Add VehicleInteractable to the vehicle object containing VehicleSeats.

Add PlayerVehicleOccupant and PlayerVehicleInteraction to the player.
Assign the player camera to PlayerVehicleOccupant.View.

Configure Disabled While Seated with:
- PlayerController
- PlayerInteractor
- InventoryInput
- HeldItemDisplay

Keep PlayerVehicleInteraction enabled to handle exiting and seat switching.
Disable VehicleEnterTester on the integration test player.

In VehicleSeats, list the seats in switching order. Element 0 should be
the driver seat. Only a seat with Is Driver ticked controls the vehicle.

Controls:
- Look at the vehicle within interaction range and press E to enter.
- Use the existing vehicle controls to drive.
- Press X while seated to move to the next seat. After the last seat,
  X returns to the driver seat. The vehicle cannot be driven from a
  passenger seat.
- Press F to exit at the current seat's configured exit point.

The test ground must use a layer included in the vehicle suspension's
Ground Mask.

Verified manually in Sandbox_Julia:
- Entry prompt and entering.
- Driving and camera look.
- Item switching and weapon use disabled while seated.
- Exiting and restoring on-foot controls.
- Door interaction after exiting.
- Repeated entry and exit.

Seat switching uses the SwitchSeat action (X) in the Vehicle map.

Verified manually in Sandbox_Jimi:
- X cycles through all seats and back to the driver seat.
- Driving input works only in the driver seat.
- Holding X switches only one seat.
- Exiting from a passenger seat uses that seat's exit point.

## Inventory HUD artwork

InventoryBarUI uses separate normal and selected slot sprites.
The selected slot has a dark background; other slots use the
lighter background. Item icons remain visible in both states.

Artwork is located in Assets/_Project/Art/Textures/Inventory/Base:
- HotbarInventoryBasePage: paper background.
- HotbarInventorySquareUnSelected: normal slot.
- HotbarInventorySquareSelected: selected slot.

Assign the slot sprites to Normal Slot Sprite and Selected Slot
Sprite on InventoryBarUI. Slot buttons use Transition: None.

The selected item's name appears above the slots and clears
when an empty slot is selected.

The layout and sprite references are saved in PlayerInventoryRig.

Verified manually:
- Selection with keys 1–5 updates slot highlighting and item name.
- Selecting an empty slot clears the name.
- Item pickup and interaction prompts still work.
- The HUD layout works on a fresh PlayerInventoryRig instance.


## Money looting from dead NPCs

Dead NPCs with money can be looted once through the existing
E-key interaction. Living NPCs retain their existing bark behaviour.

Loot Money on NonPlayableCharacter configures the amount carried.
NPCs with zero money and already looted bodies show no loot prompt.
Interaction uses the existing range and blocking-collider checks.

### Player setup

- Add PlayerWallet to the Player object above PlayerInteractor.
- Configure its starting Balance.
- Assign the wallet and Money Display on PlayerUI.

PlayerWallet owns the balance. TryAddMoney and TrySpendMoney
update it immediately and notify listeners through BalanceChanged.
PlayerUI displays the balance and refreshes when enabled.

Money does not occupy an inventory slot.
Contract rewards are outside this task.

### NPC death

Dead NPCs stop navigation and behaviour updates.
The previous two-second body destruction has been removed so
bodies remain available for looting. Automatic corpse cleanup
is not implemented.

The death impulse has been reduced and applied through the
Rigidbody's centre to keep bodies accessible.

### Sandbox_Julia verification

The scene contains a test NPC, a PointOfInterest, a baked NavMesh
and a temporary centre-screen aiming dot.

Verified manually:
- Starting balance displays immediately.
- Looting adds the configured amount and updates the HUD.
- Repeated interaction does not award money again.
- Living NPCs and bodies with zero money show no loot prompt.
- Distance and blocking colliders prevent looting.

Wallet and HUD references are currently configured on the
Sandbox_Julia scene instance.

## Reusable test button

TestButton is located in Assets/_Project/Prefabs/Test.
It uses InteractionTestButton and a non-trigger BoxCollider.

Press E while looking at the button within interaction range
to toggle its state. Active Color configures the enabled colour;
switching off restores the original material appearance.

The prompt switches between "E — Turn on" and "E — Turn off".

Verified manually in Sandbox_Julia:
- Repeated toggling updates the colour and prompt.
- Distance and blocking colliders prevent interaction.
- Door interaction and item pickup still work.

### Input Actions

Interaction input uses the project-wide InputSystem_Actions asset:

- Player/Interact — E: interact with objects.
- Player/EnterVehicle — F: enter a vehicle.
- Vehicle/ExitVehicle — F: exit a vehicle.
- Vehicle/SwitchSeat — X: switch seats.

Interact uses a single press without a Hold interaction.
Actions are enabled and disabled with their owning components.
Frame guards prevent entering and exiting on the same press.