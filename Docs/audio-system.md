# Audio integration

## Current scope

Audio is configured and manually tested in Sandbox_Julia.

The integration uses dedicated audio components that listen to gameplay
events. Sounds are triggered by completed actions or state changes.

Audio setup in other scenes and dynamically spawned NPC prefabs still
requires integration.

## Asset locations

Audio assets are stored under Assets/_Project/Audio.

- Mixers: Audio/Mixers.
- Sound effects and NPC vocalizations: Audio/SFX.
- Music: Audio/Music.

Audio scripts are stored in Assets/_Project/Scripts/Audio.

Keep Unity .meta files when moving or committing assets.

## Mixer routing

MainAudioMixer currently provides UI and SFX groups.

- UI: button clicks, inventory selection, pickup and unavailable feedback,
  money transactions, Wanted, contracts and player death.
- SFX: equipment, footsteps, world interactions, vehicles and NPC audio.

NPC voices currently use SFX. A separate voice group can be added when
independent voice volume settings are implemented.

Mixer routing is assigned through AudioSource.Output.
2D/3D playback is configured through AudioSource.Spatial Blend.

## Scene objects

### UIAudio

Uses a shared 2D AudioSource routed to UI.

Components:

- InventorySelectionSound
- WalletSound
- InteractionSound
- WantedAlertSound
- ContractSound
- GameOverSound

UIButtonSound components reference this source so button feedback can
continue after a UI panel closes.

Assign references to scene instances, not prefab assets from Project.

### EquipmentAudio

Uses a 2D AudioSource routed to SFX.

WeaponEquipmentSound listens to PlayerInventory.WeaponVisibilityChanged
and plays equip/hide feedback when visibility actually changes.

### FootstepAudio

Uses a 2D AudioSource routed to SFX.

FootstepSound listens to PlayerController.GroundDistanceMoved.
Movement distance is measured from actual horizontal displacement while
grounded.

Walking and running have separate step-distance settings.
PlayerController.IsRunning determines which setting is used.

FootstepSurface selects Exterior or Interior clips from the floor below
the player. Unmarked surfaces default to Exterior.

Four variations are available for each surface category.
The same variation index is not selected twice in succession.

### WeaponAudio

Located under the player.

Uses a 3D AudioSource routed to SFX.

WeaponAttackSound tracks the selected InventoryItemWeapon and listens to
AttackResolved.

SOInventoryItemWeapon provides:

- AttackClips: melee swings or pistol shots.
- ImpactClips: melee impacts.

An attack sound plays only when an attack is performed.
Impact feedback requires a non-empty AttackResults.hitObjects list.

Current impact feedback covers IDamageable targets. Surface-specific
wall and ground impacts are not implemented.

## UI and interaction feedback

### Buttons

UIButtonSound plays a click on button activation.

The shop Buy button intentionally has no generic click component.
Its feedback comes from the purchase outcome.

Close buttons use the shared UIAudio source.

### Inventory selection

InventorySelectionSound plays when the selected slot index changes.

Selecting the same slot again does not play another selection sound.

### Pickup and unavailable actions

PlayerInteractor exposes:

- ItemPickedUp
- ActionUnavailable

ItemPickup reports a successful pickup only after the inventory accepts
the item. Failed pickups use ReportUnavailable.

InteractionSound also listens to DealerMenuUI.PurchaseFailed.

Purchase rejection paths should use ReportPurchaseFailure so feedback
text and unavailable audio remain consistent.

### Money

WalletSound listens to PlayerWallet.BalanceChanged.

Positive changes play received feedback.
Negative changes play spent feedback.
Zero changes do not play audio.

The current MVP uses sx_interaction_money_01 for both directions.

### Wanted

WantedAlertSound listens to
WantedStateManager.OnWantedStateChange.

The alert plays when the state changes to wanted.
Returning to not wanted is silent.

The current singleton implementation can create a WantedStateManager
when one is requested but none exists in the scene.

### Contracts

ContractManager.StateChanged reports actual state transitions.

ContractSound plays:

- Started: contract accepted.
- Done: contract completed.

Other states are silent.
Setting the same state again does not replay feedback.

Sandbox_Julia contains a ContractManager scene instance.
Its optional testing UI references may remain unassigned.

### Player death

GameOverSound listens to PlayerController.HasDied and plays once.

PlayerController.TakeHit subtracts incoming damage and marks the player
dead before raising HasDied.

This integration provides death audio only. It does not implement a
game-over screen, restart flow, arrest handling or gameplay shutdown.

## World interactions

### Building door

DoorSound listens to InteractableDoor events:

- OpeningStarted: opening audio.
- Closed: closing audio after the door reaches its closed rotation.

The AudioSource is located on the door and uses 3D playback.

### Test button

WorldButtonSound listens to InteractionTestButton.Pressed.

The event is raised after the button changes state.
The source uses 3D playback.

## Vehicle audio

VehicleSound is configured under Car/VehicleAudio.

It uses separate 3D AudioSources for:

- EngineStart
- EngineIdle
- EngineDrive
- DoorAudio

VehicleSeats exposes OccupantEntered and OccupantExited events after
successful entry and exit.

Current prototype behavior:

- Occupying the driver seat starts ignition audio.
- Idle and driving loops begin after the ignition clip finishes.
- Loop volumes blend using absolute forward speed.
- Leaving the driver seat stops engine audio.
- Successful entry and exit play an opening/closing door sequence.
- Switching seats does not trigger entry/exit door events.

The audio follows driver-seat occupancy. A separate ignition system is
not implemented.

Door audio represents the interaction; it is not synchronized to a door
animation.

Drive Without Occupant is disabled for player-based sandbox testing.

## NPC audio

### Vocalizations

NPCSound uses a dedicated 3D voice AudioSource.

NonPlayableCharacter.VocalizationRequested reports:

- false: neutral vocalization.
- true: alarmed vocalization.

Neutral feedback is requested when a normal bark is created.
Accepted scare reactions request alarmed feedback.

Available variations:

- Four neutral vocalizations.
- Three alarmed vocalizations.

Cooldown and playback checks prevent overlapping reactions from the
same NPC. Alarmed audio can interrupt a neutral vocalization.

HasDied stops the current voice.

A living arms dealer opens the shop instead of creating a normal bark.
Neutral vocalizations were tested with ArmsDealerInteractable temporarily
disabled.

### Body impacts

NPCBodyImpactSound is attached to the NPC object containing its
Rigidbody and Collider.

It uses a separate 3D AudioSource and two impact variations.

Death enables collision monitoring.
The first qualifying collision with a supporting surface plays one
impact sound.

Minimum impact speed filters minor contacts.
Further collisions do not replay the sound.

### Known NPC integration limitation

The current PlayerController sends attack scare reactions to NPCs
returned by NPCManager.GetAllInstances.

NPCManager registers NPCs created through its Spawn method.
Manually placed TestCharacter is not automatically included.

Its scare vocalization was verified using a temporary direct Scare
command. Registration of manually placed NPCs remains separate work.

## Test weapon assets

Sandbox weapon audio is configured on:

- TestPistol
- TestBrickWeapon
- TestKnifeWeapon

TestBrickWeapon and TestKnifeWeapon are SOInventoryItemWeapon assets.
The older TestBrick and TestKnife assets are ordinary inventory items.

Melee test settings:

| Setting | Brick | Knife |
|---|---:|---:|
| Damage | 50 | 50 |
| Range | 2 | 1.5 |
| Cooldown | 0.7 | 0.5 |
| Clip size | 0 | 0 |
| Attacks per press | 1 | 1 |
| Can be hidden | No | Yes |

These values are provisional sandbox settings.

HeldBrick is currently used as a temporary held model where a dedicated
weapon prefab is unavailable.

## Prepared assets awaiting integration

- Newspaper raise/lower: awaiting the newspaper mechanic and agreement
  on Heat and target-marking behavior.
- Police siren loop: awaiting a police vehicle and pursuit integration.
- Ambience: prepared; placement and playback in the game scene remain
  to be verified.
- Car radio: playback implementation remains pending.
- Two radio music tracks: awaiting discussion with the music mentor.

Asset preparation and gameplay integration are tracked separately.

## Manual validation

### UI and inventory

- Button and Close feedback plays.
- Slot changes play selection feedback; repeated selection does not.
- Successful pickup plays pickup feedback.
- Failed actions play unavailable feedback.
- Money changes play transaction feedback.
- Failed purchases do not play successful payment feedback.
- Equip/hide feedback follows actual weapon visibility.

### Movement and world interactions

- Walking and running use separate footstep cadence.
- Exterior and interior floors use their matching variations.
- Standing still and pushing into a wall do not generate footsteps.
- Airborne movement does not generate footsteps.
- Door opening and completed closing play their respective sounds.
- The world test button plays feedback after activation.

### Weapons

- Pistol shots play once per performed shot.
- Empty, hidden or reloading weapons do not play attack audio.
- Brick and knife attacks in the air play swings only.
- Hits on damageable NPCs add impact feedback.
- Holding the attack button does not repeat single-press melee attacks.
- A hidden knife cannot attack.

### NPCs

- Normal interaction produces neutral vocalization.
- A direct scare reaction produces alarmed vocalization.
- Repeated reactions do not overlap voices from the same NPC.
- Death stops the voice.
- The body plays one impact on landing without repeated collision audio.

### Vehicle and state feedback

- Vehicle entry, ignition, idle/driving audio and exit play.
- Wanted activation plays an alert; deactivation is silent.
- Contract acceptance and completion play their respective feedback.
- Repeated assignment of the same contract state is silent.
- Player death plays one game-over sound.

Temporary ContextMenu debug methods used for validation should be
removed before review.

## Before opening the PR

- Remove temporary debug methods.
- Save Sandbox_Julia and all modified assets.
- Verify there are no Console errors.
- Check that audio references use the intended scene instances.
- Recheck purchase rejection after merging the weapon ownership changes.
- Include all required scripts, assets and .meta files.
- Keep source URLs and license information for imported audio available
  with the project's asset records.