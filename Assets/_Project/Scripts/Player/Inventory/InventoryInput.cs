using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInventory))]
public class InventoryInput : MonoBehaviour
{
    private PlayerInventory inventory;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null || Time.timeScale == 0f)
        {
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            inventory.SelectSlot(0);
        }

        if (keyboard.digit2Key.wasPressedThisFrame)
        {
            inventory.SelectSlot(1);
        }

        if (keyboard.digit3Key.wasPressedThisFrame)
        {
            inventory.SelectSlot(2);
        }

        if (keyboard.digit4Key.wasPressedThisFrame)
        {
            inventory.SelectSlot(3);
        }

        if (keyboard.digit5Key.wasPressedThisFrame)
        {
            inventory.SelectSlot(4);
        }
    }
}