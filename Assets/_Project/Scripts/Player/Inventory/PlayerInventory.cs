using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private InventoryItem[] slots = new InventoryItem[5];
    [SerializeField] private int selectedSlotIndex = -1;

    public event Action InventoryChanged;
    public event Action<InventoryItem> SelectedItemChanged;

    public int SlotCount => slots.Length;
    public int SelectedSlotIndex => selectedSlotIndex;

    public InventoryItem SelectedItem => GetItem(selectedSlotIndex);

    public InventoryItem GetItem(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return null;
        }

        return slots[index];
    }

    public bool TryAddItem(InventoryItem item)
    {
        if (item == null)
        {
            return false;
        }

        int emptySlotIndex = Array.IndexOf(slots, null);

        if (emptySlotIndex < 0)
        {
            return false;
        }

        slots[emptySlotIndex] = item;
        InventoryChanged?.Invoke();

        if (selectedSlotIndex == -1)
        {
            SelectSlot(emptySlotIndex);
        }
        else if (selectedSlotIndex == emptySlotIndex)
        {
            SelectedItemChanged?.Invoke(item);
        }

        return true;
    }

    public bool SelectSlot(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return false;
        }

        if (selectedSlotIndex == index)
        {
            return true;
        }
        // Stop attacking of a currently held weapon before switching to another one
        if (SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.IsAttacking = false;
            weapon.InterruptReload();
        }
        selectedSlotIndex = index;
        SelectedItemChanged?.Invoke(SelectedItem);
        return true;
    }

    public bool TryRemoveItem(int index)
    {
        if (GetItem(index) == null)
        {
            return false;
        }

        slots[index] = null;
        InventoryChanged?.Invoke();

        if (selectedSlotIndex == index)
        {
            SelectedItemChanged?.Invoke(null);
        }

        return true;
    }
}