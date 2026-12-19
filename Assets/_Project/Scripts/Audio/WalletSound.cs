using UnityEngine;

public class WalletSound : MonoBehaviour
{
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip moneyReceivedClip;
    [SerializeField] private AudioClip moneySpentClip;
    [SerializeField, Range(0f, 1f)] private float receivedVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float spentVolume = 0.5f;

    // Subscribes to actual balance changes.
    private void OnEnable()
    {
        if (wallet != null)
        {
            wallet.BalanceChanged += OnBalanceChanged;
        }
    }

    // Removes the listener to prevent duplicate playback.
    private void OnDisable()
    {
        if (wallet != null)
        {
            wallet.BalanceChanged -= OnBalanceChanged;
        }
    }

    // Plays distinct sounds for receiving and spending money.
    private void OnBalanceChanged(int balance, int change)
    {
        if (audioSource == null || change == 0)
        {
            return;
        }

        AudioClip clip = change > 0
            ? moneyReceivedClip
            : moneySpentClip;

        float volume = change > 0
            ? receivedVolume
            : spentVolume;

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}