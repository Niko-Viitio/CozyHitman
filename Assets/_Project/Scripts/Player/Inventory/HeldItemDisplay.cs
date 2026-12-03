using UnityEngine;

public class HeldItemDisplay : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Transform attachmentPoint;

    private GameObject currentModel;

    private void OnEnable()
    {
        if (inventory == null || attachmentPoint == null)
        {
            return;
        }

        inventory.SelectedItemChanged += DisplayItem;
        DisplayItem(inventory.SelectedItem);
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.SelectedItemChanged -= DisplayItem;
        }

        ClearModel();
    }

    private void DisplayItem(InventoryItem item)
    {
        ClearModel();

        if (item == null || item.HeldItemPrefab == null)
        {
            return;
        }

        currentModel = Instantiate(
            item.HeldItemPrefab, attachmentPoint, false);
    }

    private void ClearModel()
    {
        if (currentModel == null)
        {
            return;
        }

        currentModel.SetActive(false);
        Destroy(currentModel);
        currentModel = null;
    }
}