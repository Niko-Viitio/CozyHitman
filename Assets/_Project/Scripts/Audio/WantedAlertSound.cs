using UnityEngine;

public class WantedAlertSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip alertClip;

    [SerializeField, Range(0f, 1f)]
    private float volume = 0.7f;

    private WantedStateManager wantedManager;

    // Subscribes to wanted state changes without playing startup audio.
    private void OnEnable()
    {
        wantedManager = WantedStateManager.Instance;

        if (wantedManager != null)
        {
            wantedManager.OnWantedStateChange.AddListener(
                OnWantedStateChanged);
        }
    }

    // Removes the listener from the subscribed manager.
    private void OnDisable()
    {
        if (wantedManager != null)
        {
            wantedManager.OnWantedStateChange.RemoveListener(
                OnWantedStateChanged);
        }

        wantedManager = null;
    }

    // Plays the alert only when the player becomes wanted.
    private void OnWantedStateChanged(bool isWanted)
    {
        if (!isWanted || audioSource == null || alertClip == null)
        {
            return;
        }

        audioSource.PlayOneShot(alertClip, volume);
    }

}