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

    // Creates starting items and begins tracking selected weapon visibility.
    private void Awake()
    {
        InitializeInventory();

        SelectedItemChanged += TrackSelectedWeapon;
        TrackSelectedWeapon(SelectedItem);
    }

    // Creates runtime items from the starting inventory assets.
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
        // Stop attacking of a currently held weapon before switching to another one
        if (SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.OnDisarmed();
        }
        selectedSlotIndex = index;
        SelectedItemChanged?.Invoke(SelectedItem);
        return true;
    }

    // Removes an item and notifies inventory listeners.
    public bool TryRemoveItem(int index)
    {
        if (GetItem(index) == null)
        {
            return false;
        }

        // Stops weapon use before removing it from the inventory.
        if (GetItem(index) is InventoryItemWeapon weapon)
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

    private InventoryItemWeapon trackedWeapon;
    private bool lastWeaponVisible;

    public bool IsWeaponVisible =>
        SelectedItem is InventoryItemWeapon weapon && weapon.IsDrawn;

    public event Action<bool> WeaponVisibilityChanged;

    // Tracks visibility changes of the currently selected weapon.
    private void TrackSelectedWeapon(InventoryItem item)
    {
        if (trackedWeapon != null)
        {
            trackedWeapon.DrawStateChanged -= OnWeaponDrawStateChanged;
        }

        trackedWeapon = item as InventoryItemWeapon;

        if (trackedWeapon != null)
        {
            trackedWeapon.DrawStateChanged += OnWeaponDrawStateChanged;
        }

        NotifyWeaponVisibility();
    }

    // Updates visibility after the selected weapon is drawn or hidden.
    private void OnWeaponDrawStateChanged(bool isDrawn)
    {
        NotifyWeaponVisibility();
    }

    // Notifies listeners only when selected weapon visibility changes.
    private void NotifyWeaponVisibility()
    {
        bool visible = IsWeaponVisible;

        if (visible == lastWeaponVisible)
            return;

        lastWeaponVisible = visible;
        WeaponVisibilityChanged?.Invoke(visible);
    }

    // Releases internal inventory and weapon subscriptions.
    private void OnDestroy()
    {
        SelectedItemChanged -= TrackSelectedWeapon;

        if (trackedWeapon != null)
        {
            trackedWeapon.DrawStateChanged -= OnWeaponDrawStateChanged;
        }
    }
}