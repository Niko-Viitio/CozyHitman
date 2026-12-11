using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
public class InventorySandboxTest : MonoBehaviour
{
    [SerializeField] private SOInventoryItem testItemAsset;

    private PlayerInventory inventory;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
    }

    [ContextMenu("Add Test Item")]
    private void AddTestItem()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        InventoryItem testItem;
        if (testItemAsset is SOInventoryItemWeapon weaponAsset)  testItem = new InventoryItemWeapon(weaponAsset);
        else testItem = new InventoryItem(testItemAsset);
        
        bool added = inventory.TryAddItem(testItem);

        Debug.Log(added
            ? "Test item added."
            : "Cannot add item: inventory is full or test item is missing.");
    }

    [ContextMenu("Remove Selected Item")]
    private void RemoveSelectedItem()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        inventory.TryRemoveItem(inventory.SelectedSlotIndex);
    }
}