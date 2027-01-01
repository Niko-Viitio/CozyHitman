using UnityEngine;

public class ContractSound : MonoBehaviour
{
    [SerializeField] private ContractManager contractManager;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip acceptedClip;
    [SerializeField] private AudioClip completedClip;

    [SerializeField, Range(0f, 1f)]
    private float volume = 0.7f;

    // Subscribes to actual contract state changes.
    private void OnEnable()
    {
        if (contractManager != null)
        {
            contractManager.StateChanged += OnStateChanged;
        }
    }

    // Removes the contract state listener.
    private void OnDisable()
    {
        if (contractManager != null)
        {
            contractManager.StateChanged -= OnStateChanged;
        }
    }

    // Plays feedback when a contract is accepted or completed.
    private void OnStateChanged(ContractState state)
    {
        AudioClip clip;

        switch (state)
        {
            case ContractState.Started:
                clip = acceptedClip;
                break;

            case ContractState.Done:
                clip = completedClip;
                break;

            default:
                return;
        }

        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}