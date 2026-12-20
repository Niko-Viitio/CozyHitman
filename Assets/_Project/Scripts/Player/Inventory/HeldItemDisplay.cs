using UnityEngine;

public class HeldItemDisplay : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Transform attachmentPoint;

    private GameObject currentModel;
    private InventoryItemWeapon displayedWeapon;

    // Subscribes to selection changes and displays the current item.
    private void OnEnable()
    {
        if (inventory == null || attachmentPoint == null)
        {   
            return;
        }

        inventory.SelectedItemChanged += DisplayItem;
        DisplayItem(inventory.SelectedItem);
    }

    // Removes subscriptions and clears the held model.
    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.SelectedItemChanged -= DisplayItem;
        }

        ClearModel();
    }

    // Creates the selected item's model and tracks weapon visibility.
    private void DisplayItem(InventoryItem item)
    {
        ClearModel();

        displayedWeapon = item as InventoryItemWeapon;

        if (displayedWeapon != null)
        {
            displayedWeapon.DrawStateChanged += OnDrawStateChanged;
        }

        if (item == null || item.HeldItemPrefab == null)
        {
            return;
        }

        currentModel = Instantiate(
            item.HeldItemPrefab, attachmentPoint, false);

        if (displayedWeapon != null)
        {
            OnDrawStateChanged(displayedWeapon.IsDrawn);
        }
    }

    // Shows or hides the model without recreating it.
    private void OnDrawStateChanged(bool isDrawn)
    {
        if (currentModel != null)
        {
            currentModel.SetActive(isDrawn);
        }
    }

    // Releases the previous weapon subscription and model.
    private void ClearModel()
    {
        if (displayedWeapon != null)
        {
            displayedWeapon.DrawStateChanged -= OnDrawStateChanged;
            displayedWeapon = null;
        }

        if (currentModel == null)
        { 
            return;
        }

        currentModel.SetActive(false);
        Destroy(currentModel);
        currentModel = null;
    }
}