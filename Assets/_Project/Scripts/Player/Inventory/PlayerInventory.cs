using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private SOInventoryItem[] _startingInventory = new SOInventoryItem[5];
    private InventoryItem[] slots = new InventoryItem[5];
    [SerializeField] private int selectedSlotIndex = -1;

    public event Action InventoryChanged;
    public event Action<InventoryItem> SelectedItemChanged;

    public int SlotCount => slots.Length;
    public int SelectedSlotIndex => selectedSlotIndex;

    public InventoryItem SelectedItem => GetItem(selectedSlotIndex);

    private void Awake()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        for (int i = 0; i < _startingInventory.Length; i++)
        {
            if (_startingInventory[i] == null) continue; // skip null entry
            SOInventoryItem startingObject = _startingInventory[i];
            if (startingObject is SOInventoryItemWeapon weapon)
                slots[i] = new InventoryItemWeapon(weapon);
            else
                slots[i] = new InventoryItem(startingObject);
        }
    }
    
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
            weapon.OnDisarmed();
        }
        selectedSlotIndex = index;
        SelectedItemChanged?.Invoke(SelectedItem);
        return true;
    }

    // Checks for an empty slot or an existing weapon to replace.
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

    // Replaces owned weapons while preserving non-weapon items.
    public bool CanReceiveWeapon()
    {
        foreach (InventoryItem item in slots)
        {
            if (item == null || item is InventoryItemWeapon)
            {
                return true;
            }
        }

        return false;
    }

    public bool TryReplaceWeapon(InventoryItemWeapon newWeapon)
    {
        if (newWeapon == null)
        {
            return false;
        }

        int targetIndex = -1;

        // Prefer replacing an existing weapon.
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] is InventoryItemWeapon)
            {
                targetIndex = i;
                break;
            }
        }

        // First weapon purchase needs an empty slot.
        if (targetIndex < 0)
        {
            targetIndex = Array.IndexOf(slots, null);
        }

        if (targetIndex < 0)
        {
            return false;
        }

        bool selectNewWeapon =
            selectedSlotIndex == -1 ||
            SelectedItem is InventoryItemWeapon ||
            selectedSlotIndex == targetIndex;

        // Remove previous weapons, preserving other items.
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] is InventoryItemWeapon oldWeapon)
            {
                oldWeapon.OnDisarmed();
                slots[i] = null;
            }
        }

        slots[targetIndex] = newWeapon;

        if (selectNewWeapon)
        {
            selectedSlotIndex = targetIndex;
        }

        InventoryChanged?.Invoke();

        if (selectNewWeapon)
        {
            SelectedItemChanged?.Invoke(newWeapon);
        }

        return true;
    }
}