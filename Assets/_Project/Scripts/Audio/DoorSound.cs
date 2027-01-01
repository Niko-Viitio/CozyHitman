using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DoorSound : MonoBehaviour
{
    [SerializeField] private InteractableDoor door;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;
    [SerializeField, Range(0f, 1f)] private float openVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float closeVolume = 0.6f;

    private AudioSource audioSource;

    // Caches the door's spatial audio source.
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Subscribes to door opening and completed closing.
    private void OnEnable()
    {
        if (door == null)
        {
            return;
        }

        door.OpeningStarted += PlayOpen;
        door.Closed += PlayClose;
    }

    // Removes listeners to prevent duplicate playback.
    private void OnDisable()
    {
        if (door == null)
        {
            return;
        }

        door.OpeningStarted -= PlayOpen;
        door.Closed -= PlayClose;
    }

    // Plays the opening sound at the start of movement.
    private void PlayOpen()
    {
        PlayClip(openClip, openVolume);
    }

    // Plays the closing sound when the door reaches its frame.
    private void PlayClose()
    {
        PlayClip(closeClip, closeVolume);
    }

    // Plays a clip through the door's audio source.
    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null)
        {
            return;
        }

        audioSource.PlayOneShot(clip, volume);
    }
}