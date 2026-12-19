using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;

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

    // Closes the open shop when Escape is pressed.
    private void Update()
    {
        if (IsOpen &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    // Opens the shop and disables gameplay controls.
    public void Open()
    {
        if (IsOpen || panel == null || Time.timeScale == 0f)
        {
            return;
        }

        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        previousStates = new bool[disabledWhileOpen.Length];
        IsOpen = true;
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

    // Buys a weapon while preserving non-weapon inventory items.
    public void BuyWeapon(SOInventoryItemWeapon weapon, int price)
    {
        if (!IsOpen || purchaseInProgress || Time.timeScale == 0f)
            return;

        if (weapon == null || price < 0 ||
            wallet == null || inventory == null)
        {
            ReportPurchaseFailure("Shop is not configured.");
            return;
        }

        purchaseInProgress = true;

        try
        {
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

            if (!inventory.TryReplaceWeapon(purchasedWeapon))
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
}