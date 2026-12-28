# Arms dealer

## Behaviour

- Press E while looking at a living dealer within interaction range.
- The menu displays the weapon icon, name, price and Buy button.
- Displayed prices and purchase payments use SOInventoryItemWeapon.Price.
- Purchases use PlayerWallet.
- Buying requires an empty slot and no weapons in the inventory.
- Any InventoryItemWeapon in any slot blocks purchasing another weapon.
- This includes picked-up and purchased weapons, whether selected,
  unselected, drawn or hidden.
- A blocked purchase shows "You already own a weapon."
- Purchases do not replace existing weapons.
- Rejected purchases leave money, inventory, ammunition and draw state
  unchanged.
- Non-weapon items are preserved.
- Feedback reports success, an already owned weapon,
  insufficient funds or insufficient space.
- Close or Escape closes the menu.
- Gameplay controls are disabled while shopping and restored on close.

## Purchase validation

DealerMenuUI checks the vendor and shop configuration before buying.

It then checks for an owned weapon before checking available space,
funds or processing payment.

PlayerInventory.HasWeapon checks all inventory slots.
After validation, the purchased weapon is added through TryAddItem.
The shop does not use TryReplaceWeapon.

This restriction applies to purchases. It does not change the rules
for picking up weapons from the world.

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

### Successful purchase

1. Start without a weapon, with an empty slot and sufficient funds.
2. Open the shop and buy the pistol.
3. Verify that the asset price is deducted and one weapon is added.
4. Verify that non-weapon items remain unchanged.

### Weapon already owned

1. After buying a pistol, attempt another purchase.
2. Expect "You already own a weapon."
3. Verify that the balance, inventory, selected slot, ammunition
   and draw state remain unchanged by the rejected purchase.
4. Restart and pick up a pistol from the world before shopping.
5. Verify that purchasing is blocked.
6. Repeat with the weapon unselected, hidden and drawn.
7. Verify that the restriction also applies when all slots are occupied.

### Other purchase failures

- Without an owned weapon, try buying with insufficient funds:
  money and inventory must remain unchanged.
- Fill all slots with non-weapon items:
  buying must show "Not enough inventory space." without spending money.

### Asset prices

1. Without an owned weapon, set TestPistol.Price to 30 before Play Mode.
2. Verify that the shop displays $30 and buying changes $100 to $70.
3. Stop Play Mode, set Price to 150 and restart without an owned weapon.
4. Verify that the shop displays $150 and rejects the purchase
   without changing money or inventory.
5. Restore TestPistol.Price to 50 after testing.

### Vendor and menu lifecycle

- Close with Close or Escape and verify that gameplay controls
  and cursor state are restored.
- Kill the vendor: the shop cannot reopen, but money can be looted once.
- Kill the vendor while shopping: the menu closes, controls return,
  and the balance and inventory remain unchanged.