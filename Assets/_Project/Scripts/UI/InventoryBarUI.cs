using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryBarUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Button[] slotButtons;
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private TMP_Text selectedItemText;

    [SerializeField] private Sprite normalSlotSprite;
    [SerializeField] private Sprite selectedSlotSprite;

    private void OnEnable()
    {
        if (inventory == null)
        {
            return;
        }

        inventory.InventoryChanged += Refresh;
        inventory.SelectedItemChanged += HandleSelectionChanged;
        Refresh();
    }

    private void Start()
    {
        if (inventory != null)
        {
            Refresh();
        }
    }

    private void OnDisable()
    {
        if (inventory == null)
        {
            return;
        }

        inventory.InventoryChanged -= Refresh;
        inventory.SelectedItemChanged -= HandleSelectionChanged;
    }

    public void SelectSlot(int index)
    {
        if (inventory != null)
        {
            inventory.SelectSlot(index);
        }
    }

    private void HandleSelectionChanged(InventoryItem item)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (selectedItemText != null)
        {
            InventoryItem selectedItem = inventory.SelectedItem;

            selectedItemText.text = selectedItem != null
                ? selectedItem.DisplayName
                : string.Empty;
        }

        for (int i = 0; i < slotButtons.Length; i++)
        {
            InventoryItem item = inventory.GetItem(i);
            bool slotExists = i < inventory.SlotCount;

            if (i < slotIcons.Length && slotIcons[i] != null)
            {
                Image icon = slotIcons[i];
                icon.sprite = item != null ? item.Icon : null;
                icon.enabled = icon.sprite != null;
                icon.preserveAspect = true;
                icon.raycastTarget = false;
            }

            Button button = slotButtons[i];

            if (button == null)
            {
                continue;
            }

            button.interactable = slotExists;

            TMP_Text label = button.GetComponentInChildren<TMP_Text>();

            if (label != null)
            {
                label.text = $"{i + 1}";
            }

            if (button.targetGraphic is Image background)
            {
                bool isSelected =
                    slotExists && inventory.SelectedSlotIndex == i;

                background.sprite = isSelected
                    ? selectedSlotSprite
                    : normalSlotSprite;

                background.color = Color.white;
                background.type = Image.Type.Simple;
                background.preserveAspect = true;
            }
        }
    }
}