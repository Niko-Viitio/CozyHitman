using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DealerWeaponRowUI : MonoBehaviour
{
    [SerializeField] private SOInventoryItemWeapon weapon;
    [SerializeField] private Image weaponIcon;
    [SerializeField] private TMP_Text weaponName;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private DealerMenuUI menu;

    public SOInventoryItemWeapon Weapon => weapon;
    public int Price => weapon != null ? weapon.Price : 0;

    // Refreshes the row using the assigned weapon asset.
    private void OnEnable()
    {
        if (weaponName != null)
        {
            weaponName.text =
                weapon != null ? weapon.DisplayName : "";
        }

        if (priceText != null)
        {
            priceText.text =
                weapon != null ? $"${Price}" : "";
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

    // Requests a purchase using the weapon asset's price.
    public void Buy()
    {
        if (menu != null)
        {
            menu.BuyWeapon(weapon);
        }
    }
}