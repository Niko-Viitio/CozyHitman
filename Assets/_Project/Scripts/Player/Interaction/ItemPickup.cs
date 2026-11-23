using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private InventoryItem item;

    private bool collected;

    public string InteractionPrompt =>
        item != null ? $"E — Pick up {item.DisplayName}" : "";

    public void Interact(PlayerInteractor interactor)
    {
        if (collected || item == null || interactor.Inventory == null)
        {
            return;
        }

        if (!interactor.Inventory.TryAddItem(item))
        {
            interactor.ShowFeedback("Inventory is full");
            return;
        }

        collected = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}