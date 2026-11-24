using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryBarUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Button[] slotButtons;
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private TMP_Text selectedItemText;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField]
    private Color selectedColor =
        new Color(0.5f, 0.85f, 1f);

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
                : "Empty";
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

            button.targetGraphic.color =
                slotExists && inventory.SelectedSlotIndex == i
                    ? selectedColor
                    : normalColor;
        }
    }
}