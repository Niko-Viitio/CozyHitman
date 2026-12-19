# Arms dealer

## Behaviour

- Press E while looking at the dealer within interaction range.
- The menu displays the weapon icon, name, price and Buy button.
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

DealerWeaponRowUI is on WeaponRow. Assign its menu, weapon,
price and display references.

BuyButton calls DealerWeaponRowUI.Buy().
CloseButton calls DealerMenuUI.Close().
ArmsDealerInteractable references the menu.

## Current scope

The dealer is a test capsule in Sandbox_Julia.
The catalogue currently contains one test pistol.
Price is stored on the row until integration with the weapon-data changes.

## Manual testing

- Purchase with sufficient funds: money is deducted and a weapon is added.
- Purchase again: the previous weapon is replaced; other items remain.
- Insufficient funds: balance and inventory remain unchanged.
- Full inventory without weapons: purchase fails without spending money.
- Close the menu and verify that gameplay controls are restored.