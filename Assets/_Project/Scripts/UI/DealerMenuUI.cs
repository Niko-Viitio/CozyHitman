using System;
using NPC;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DealerMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Behaviour[] disabledWhileOpen;
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text feedbackText;

    private bool purchaseInProgress;
    private bool[] previousStates;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;

    private ArmsDealerInteractable activeVendor;
    private NonPlayableCharacter subscribedNpc;

    public bool IsOpen { get; private set; }

    public event Action PurchaseFailed;

    // Hides the shop panel on startup.
    private void Awake()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    // Closes the shop if its vendor becomes unavailable or Escape is pressed.
    private void Update()
    {
        if (!IsOpen)
        {
            return;
        }

        if (activeVendor == null || !activeVendor.CanTrade)
        {
            Close();
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    // Opens a living vendor's shop and disables gameplay controls.
    public void Open(ArmsDealerInteractable vendor)
    {
        if (IsOpen || panel == null || Time.timeScale == 0f ||
            vendor == null || !vendor.CanTrade)
        {
            return;
        }

        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        previousStates = new bool[disabledWhileOpen.Length];

        IsOpen = true;
        activeVendor = vendor;
        subscribedNpc = vendor.NPC;
        subscribedNpc.HasDied += OnNpcDied;

        ShowFeedback("");

        for (int i = 0; i < disabledWhileOpen.Length; i++)
        {
            Behaviour component = disabledWhileOpen[i];

            if (component == null || component == this)
            {
                continue;
            }

            previousStates[i] = component.enabled;
            component.enabled = false;
        }

        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Closes the shop and restores controls and cursor state.
    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;

        if (subscribedNpc != null)
        {
            subscribedNpc.HasDied -= OnNpcDied;
        }

        subscribedNpc = null;
        activeVendor = null;

        if (panel != null)
        {
            panel.SetActive(false);
        }

        for (int i = 0; i < disabledWhileOpen.Length; i++)
        {
            Behaviour component = disabledWhileOpen[i];

            if (component != null && component != this)
            {
                component.enabled = previousStates[i];
            }
        }

        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    // Restores gameplay state when the menu component is disabled.
    private void OnDisable()
    {
        Close();
    }

    // Buys from a living vendor using the weapon asset's price.
    public void BuyWeapon(SOInventoryItemWeapon weapon)
    {
        if (!IsOpen || purchaseInProgress || Time.timeScale == 0f)
        {
            return;
        }
        if (activeVendor == null || !activeVendor.CanTrade)
        {
            Close();
            return;
        }

        if (weapon == null || wallet == null || inventory == null)
        {
            ReportPurchaseFailure("Shop is not configured.");
            return;
        }

        int price = weapon.Price;

        if (price < 0)
        {
            ShowFeedback("Weapon price is invalid.");
            return;
        }

        purchaseInProgress = true;

        try
        {
            if (inventory.HasWeapon())
            {
                ShowFeedback("You already own a weapon.");
                return;
            }

            if (!inventory.CanReceiveWeapon())
            {
                ReportPurchaseFailure("Not enough inventory space.");
                return;
            }

            if (wallet.Balance < price)
            {
                ReportPurchaseFailure("Not enough money.");
                return;
            }

            InventoryItemWeapon purchasedWeapon =
                new InventoryItemWeapon(weapon);

            if (price > 0 && !wallet.TrySpendMoney(price))
            {
                ReportPurchaseFailure("Payment failed.");
                return;
            }

            if (!inventory.TryAddItem(purchasedWeapon))
            {
                if (price > 0)
                {
                    wallet.TryAddMoney(price);
                }

                ReportPurchaseFailure("Not enough inventory space.");
                return;
            }

            ShowFeedback($"Purchased {weapon.DisplayName}.");
        }
        finally
        {
            purchaseInProgress = false;
        }
    }

    // Displays the result of the latest purchase attempt.
    private void ShowFeedback(string message)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
        }
    }

    // Displays a purchase failure and notifies feedback listeners.
    private void ReportPurchaseFailure(string message)
    {
        ShowFeedback(message);
        PurchaseFailed?.Invoke();
    }

    // Closes the shop immediately when its NPC dies.
    private void OnNpcDied(HitData hitData)
    {
        Close();
    }
}