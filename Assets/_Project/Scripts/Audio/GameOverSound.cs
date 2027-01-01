using UnityEngine;

public class GameOverSound : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gameOverClip;

    [SerializeField, Range(0f, 1f)]
    private float volume = 0.7f;

    private bool hasPlayed;

    // Subscribes to the player's death event.
    private void OnEnable()
    {
        if (player != null)
        {
            player.HasDied += OnPlayerDied;
        }
    }

    // Removes the player's death listener.
    private void OnDisable()
    {
        if (player != null)
        {
            player.HasDied -= OnPlayerDied;
        }
    }

    // Plays the game-over sound once when the player dies.
    private void OnPlayerDied(HitData hitData)
    {
        if (hasPlayed || audioSource == null || gameOverClip == null)
        {
            return;
        }

        hasPlayed = true;
        audioSource.PlayOneShot(gameOverClip, volume);
    }
}