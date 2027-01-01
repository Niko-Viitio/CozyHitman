using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private Button button;

    // Caches the button used to trigger the sound.
    private void Awake()
    {
        button = GetComponent<Button>();
    }

    // Subscribes to mouse and keyboard button activation.
    private void OnEnable()
    {
        button.onClick.AddListener(PlayClick);
    }

    // Removes the listener to prevent duplicate playback.
    private void OnDisable()
    {
        button.onClick.RemoveListener(PlayClick);
    }

    // Plays the assigned click through the shared UI source.
    private void PlayClick()
    {
        if (audioSource == null || clickClip == null)
        {
            return;
        }

        audioSource.PlayOneShot(clickClip, volume);
    }
}