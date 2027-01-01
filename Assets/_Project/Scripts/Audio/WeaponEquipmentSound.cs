using UnityEngine;

public class WeaponEquipmentSound : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip equipClip;
    [SerializeField] private AudioClip hideClip;

    [SerializeField, Range(0f, 1f)] private float equipVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float hideVolume = 0.5f;

    private bool previousVisibility;
    private bool hasStarted;

    // Tracks visibility without playing a sound when enabled.
    private void OnEnable()
    {
        if (inventory == null)
        {
            return;
        }

        previousVisibility = inventory.IsWeaponVisible;
        inventory.WeaponVisibilityChanged += OnVisibilityChanged;
    }

    // Records the initial state after scene initialization.
    private void Start()
    {
        if (inventory != null)
        {
            previousVisibility = inventory.IsWeaponVisible;
        }

        hasStarted = true;
    }

    // Removes the listener to prevent duplicate playback.
    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.WeaponVisibilityChanged -= OnVisibilityChanged;
        }
    }

    // Plays equipment feedback only when visibility changes.
    private void OnVisibilityChanged(bool isVisible)
    {
        if (previousVisibility == isVisible)
        {
            return;
        }

        previousVisibility = isVisible;

        if (!hasStarted || audioSource == null)
        {
            return;
        }

        AudioClip clip = isVisible ? equipClip : hideClip;
        float volume = isVisible ? equipVolume : hideVolume;

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}