using UnityEngine;

public class InventorySelectionSound : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip selectionClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.4f;

    private int previousSlotIndex;

    // Tracks selection changes without playing a startup sound.
    private void OnEnable()
    {
        if (inventory == null)
        {
            return;
        }

        previousSlotIndex = inventory.SelectedSlotIndex;
        inventory.SelectedItemChanged += OnSelectedItemChanged;
    }

    // Removes the listener to prevent duplicate playback.
    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.SelectedItemChanged -= OnSelectedItemChanged;
        }
    }

    // Plays only when the selected slot index actually changes.
    private void OnSelectedItemChanged(InventoryItem item)
    {
        int currentSlotIndex = inventory.SelectedSlotIndex;

        if (currentSlotIndex == previousSlotIndex)
        {
            return;
        }

        previousSlotIndex = currentSlotIndex;

        if (audioSource == null || selectionClip == null)
        {
            return;
        }

        audioSource.PlayOneShot(selectionClip, volume);
    }
}