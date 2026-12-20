using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WorldButtonSound : MonoBehaviour
{
    [SerializeField] private InteractionTestButton button;
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource audioSource;

    // Caches the button's spatial audio source.
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Subscribes to successful button presses.
    private void OnEnable()
    {
        if (button != null)
        {
            button.Pressed += PlayClick;
        }
    }

    // Removes the listener to prevent duplicate playback.
    private void OnDisable()
    {
        if (button != null)
        {
            button.Pressed -= PlayClick;
        }
    }

    // Plays one click when the button changes state.
    private void PlayClick()
    {
        if (clickClip == null)
        {
            return;
        }

        audioSource.PlayOneShot(clickClip, volume);
    }
}