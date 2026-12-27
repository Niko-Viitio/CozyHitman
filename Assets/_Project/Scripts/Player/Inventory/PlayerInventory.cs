using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private SOInventoryItem[] _startingInventory =
        new SOInventoryItem[5];

    [SerializeField] private int selectedSlotIndex = -1;

    private InventoryItem[] slots = new InventoryItem[5];
    private InventoryItemWeapon trackedWeapon;
    private bool lastWeaponVisible;

    public event Action InventoryChanged;
    public event Action<InventoryItem> SelectedItemChanged;
    public event Action<bool> WeaponVisibilityChanged;

    public int SlotCount => slots.Length;
    public int SelectedSlotIndex => selectedSlotIndex;
    public InventoryItem SelectedItem => GetItem(selectedSlotIndex);

    public bool IsWeaponVisible =>
        SelectedItem is InventoryItemWeapon weapon && weapon.IsDrawn;

    // Creates starting items and tracks selected weapon visibility.
    private void Awake()
    {
        InitializeInventory();

        SelectedItemChanged += TrackSelectedWeapon;
        TrackSelectedWeapon(SelectedItem);
    }

    // Creates runtime items from the starting inventory assets.
    private void InitializeInventory()
    {
        for (int i = 0;
             i < _startingInventory.Length && i < slots.Length;
             i++)
        {
            SOInventoryItem startingObject = _startingInventory[i];

            if (startingObject == null)
            {
                continue;
            }

            if (startingObject is SOInventoryItemWeapon weapon)
            {
                slots[i] = new InventoryItemWeapon(weapon);
            }
            else
            {
                slots[i] = new InventoryItem(startingObject);
            }
        }
    }

    // Returns the item at the given slot, or null.
    public InventoryItem GetItem(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return null;
        }

        return slots[index];
    }

    // Adds an item to the first available slot.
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

    // Selects a slot and stops using the previous weapon.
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

        if (SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.OnDisarmed();
        }

        selectedSlotIndex = index;
        SelectedItemChanged?.Invoke(SelectedItem);
        return true;
    }

    // Stops and removes an item, then notifies inventory listeners.
    public bool TryRemoveItem(int index)
    {
        InventoryItem item = GetItem(index);

        if (item == null)
        {
            return false;
        }

        if (item is InventoryItemWeapon weapon)
        {
            weapon.OnDisarmed();
        }

        slots[index] = null;
        InventoryChanged?.Invoke();

        if (selectedSlotIndex == index)
        {
            SelectedItemChanged?.Invoke(null);
        }

        return true;
    }

    // Checks all slots for a weapon regardless of selection or draw state.
    public bool HasWeapon()
    {
        foreach (InventoryItem item in slots)
        {
            if (item is InventoryItemWeapon)
            {
                return true;
            }
        }

        return false;
    }

    // Checks for an empty slot or an existing weapon to replace.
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

    // Replaces owned weapons while preserving non-weapon items.
    public bool TryReplaceWeapon(InventoryItemWeapon newWeapon)
    {
        if (newWeapon == null)
        {
            return false;
        }

        int targetIndex = -1;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] is InventoryItemWeapon)
            {
                targetIndex = i;
                break;
            }
        }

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

    // Conceals the selected weapon when allowed and tracks its state.
    private void TrackSelectedWeapon(InventoryItem item)
    {
        if (trackedWeapon != null)
        {
            trackedWeapon.DrawStateChanged -= OnWeaponDrawStateChanged;
        }

        trackedWeapon = item as InventoryItemWeapon;

        if (trackedWeapon != null)
        {
            if (trackedWeapon.CanBeHidden)
            {
                trackedWeapon.SetDrawn(false);
            }

            trackedWeapon.DrawStateChanged += OnWeaponDrawStateChanged;
        }

        NotifyWeaponVisibility();
    }

    // Updates visibility after the selected weapon is drawn or hidden.
    private void OnWeaponDrawStateChanged(bool isDrawn)
    {
        NotifyWeaponVisibility();
    }

    // Notifies listeners only when weapon visibility changes.
    private void NotifyWeaponVisibility()
    {
        bool visible = IsWeaponVisible;

        if (visible == lastWeaponVisible)
        {
            return;
        }

        lastWeaponVisible = visible;
        WeaponVisibilityChanged?.Invoke(visible);
    }

    // Releases inventory and weapon subscriptions.
    private void OnDestroy()
    {
        SelectedItemChanged -= TrackSelectedWeapon;

        if (trackedWeapon != null)
        {
            trackedWeapon.DrawStateChanged -= OnWeaponDrawStateChanged;
        }
    }
}