using UnityEngine;

public class InteractionSound : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private DealerMenuUI dealerMenu;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip unavailableClip;

    [SerializeField, Range(0f, 1f)] private float pickupVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float unavailableVolume = 0.5f;

    // Subscribes to interaction and purchase results.
    private void OnEnable()
    {
        if (interactor != null)
        {
            interactor.ItemPickedUp += PlayPickup;
            interactor.ActionUnavailable += PlayUnavailable;
        }

        if (dealerMenu != null)
        {
            dealerMenu.PurchaseFailed += PlayUnavailable;
        }
    }

    // Removes listeners to prevent duplicate playback.
    private void OnDisable()
    {
        if (interactor != null)
        {
            interactor.ItemPickedUp -= PlayPickup;
            interactor.ActionUnavailable -= PlayUnavailable;
        }

        if (dealerMenu != null)
        {
            dealerMenu.PurchaseFailed -= PlayUnavailable;
        }
    }

    // Plays feedback after an item was successfully collected.
    private void PlayPickup()
    {
        PlayClip(pickupClip, pickupVolume);
    }

    // Plays feedback for a rejected interaction or purchase.
    private void PlayUnavailable()
    {
        PlayClip(unavailableClip, unavailableVolume);
    }

    // Plays an assigned clip through the shared audio source.
    private void PlayClip(AudioClip clip, float volume)
    {
        if (audioSource == null || clip == null)
        {
            return;
        }

        audioSource.PlayOneShot(clip, volume);
    }
}