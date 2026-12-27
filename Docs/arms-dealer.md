# Arms dealer

## Behaviour

- Press E while looking at a living dealer within interaction range.
- The menu displays the weapon icon, name, price and Buy button.
- Displayed prices and purchase payments use SOInventoryItemWeapon.Price.
- Purchases use PlayerWallet.
- Buying replaces existing weapons and preserves non-weapon items.
- An existing weapon can be replaced even when every slot is occupied.
- A first weapon purchase requires an empty slot.
- Failed purchases leave the balance and inventory unchanged.
- Feedback reports success, insufficient funds or insufficient space.
- Close or Escape closes the menu.
- Gameplay controls are disabled while shopping and restored on close.

## Scene setup

DealerMenuUI is on InventoryCanvas. Assign:

- Panel: DealerPanel.
- Wallet: the player's PlayerWallet.
- Inventory: the player's PlayerInventory.
- Feedback Text: DealerPanel/FeedbackText.
- Disabled While Open: gameplay components to temporarily disable.

DealerWeaponRowUI is on WeaponRow. Assign its menu, weapon
and display references. There is no separate row price.

BuyButton calls DealerWeaponRowUI.Buy().
CloseButton calls DealerMenuUI.Close().

ArmsDealerInteractable and NonPlayableCharacter must be attached
to the same GameObject. Assign DealerMenuUI to the dealer's Menu field.

## Vendor lifecycle

NonPlayableCharacter is the only IInteractable entry point on the vendor.
It delegates living-vendor interactions to ArmsDealerInteractable
and handles dead-NPC looting itself.

ArmsDealerInteractable is located in Scripts/NPC and does not
implement IInteractable. Its NPC property exposes the owning character.

- Living vendors show the shop prompt and can open the menu.
- The menu tracks the vendor that opened it.
- Vendor death immediately closes the menu and restores controls
  and cursor state.
- Purchases are rejected when the vendor is dead or unavailable.
- Dead vendors retain the normal NPC money-looting interaction.
- Disabling or removing the vendor also closes its open menu.

DealerMenuUI.Open requires the interacting ArmsDealerInteractable.

## Current scope

The test vendor is TestCharacter in Sandbox_Julia.
The catalogue currently contains one test pistol.
TestPistol.Price is set to 50 for sandbox testing.

## Manual testing

- Purchase with sufficient funds: money is deducted and a weapon is added.
- Purchase again: the previous weapon is replaced; other items remain.
- Insufficient funds: balance and inventory remain unchanged.
- Full inventory without weapons: purchase fails without spending money.
- Close the menu and verify that gameplay controls are restored.
- Kill the vendor: the shop cannot reopen, but money can be looted once.
- Kill the vendor while shopping: the menu closes, controls return,
  and the balance and inventory remain unchanged.
- Set TestPistol.Price to 30 before Play Mode:
  the shop displays $30 and a purchase changes $100 to $70.
- Set Price to 150 and restart:
  the shop displays $150 and rejects the purchase without changes.
- Restore TestPistol.Price to 50 after testing.