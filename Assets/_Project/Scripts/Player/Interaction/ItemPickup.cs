using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private SOInventoryItem item;

    private bool collected;

    public string InteractionPrompt =>
        item != null ? $"E — Pick up {item.DisplayName}" : "";

    // Adds the item and reports whether the pickup succeeded.
    public void Interact(PlayerInteractor interactor)
    {
        if (collected || item == null ||
            interactor == null || interactor.Inventory == null)
        {
            return;
        }

        InventoryItem runtimeItem = item is SOInventoryItemWeapon weaponAsset
            ? new InventoryItemWeapon(weaponAsset)
            : new InventoryItem(item);

        if (!interactor.Inventory.TryAddItem(runtimeItem))
        {
            interactor.ReportUnavailable("Inventory is full");
            return;
        }

        collected = true;
        interactor.NotifyItemPickedUp();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}