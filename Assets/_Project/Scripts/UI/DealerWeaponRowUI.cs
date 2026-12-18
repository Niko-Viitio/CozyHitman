using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DealerWeaponRowUI : MonoBehaviour
{
    [SerializeField] private SOInventoryItemWeapon weapon;
    [SerializeField, Min(0)] private int price = 50;

    [SerializeField] private Image weaponIcon;
    [SerializeField] private TMP_Text weaponName;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private DealerMenuUI menu;

    public SOInventoryItemWeapon Weapon => weapon;
    public int Price => price;

    // Refreshes the weapon icon, name and displayed price.
    private void OnEnable()
    {
        if (weaponName != null)
        {
            weaponName.text =
                weapon != null ? weapon.DisplayName : "";
        }

        if (priceText != null)
        {
            priceText.text = $"${price}";
        }

        if (weaponIcon != null)
        {
            weaponIcon.sprite =
                weapon != null ? weapon.Icon : null;

            weaponIcon.enabled = weaponIcon.sprite != null;
            weaponIcon.preserveAspect = true;
            weaponIcon.raycastTarget = false;
        }
    }

    // Sends this row's weapon and price to the shop.
    public void Buy()
    {
        if (menu != null)
        {
            menu.BuyWeapon(weapon, price);
        }
    }
}