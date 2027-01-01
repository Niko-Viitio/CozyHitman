using NPC;
using UnityEngine;

[RequireComponent(typeof(NonPlayableCharacter))]
public class NPCBodyImpactSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] impactClips;

    [SerializeField, Range(0f, 1f)]
    private float volume = 0.7f;

    [SerializeField, Min(0f)]
    private float minimumImpactSpeed = 0.5f;

    private NonPlayableCharacter npc;
    private bool waitingForImpact;
    private bool impactPlayed;

    // Caches the NPC whose body collisions are monitored.
    private void Awake()
    {
        npc = GetComponent<NonPlayableCharacter>();
    }

    // Subscribes to death without replaying an existing body's impact.
    private void OnEnable()
    {
        npc.HasDied += OnNpcDied;
    }

    // Removes the death listener.
    private void OnDisable()
    {
        npc.HasDied -= OnNpcDied;
    }

    // Enables impact detection after death.
    private void OnNpcDied(HitData hitData)
    {
        waitingForImpact = true;
    }

    // Checks new contacts for a body impact.
    private void OnCollisionEnter(Collision collision)
    {
        TryPlayImpact(collision);
    }

    // Detects impacts when the body was already touching the floor.
    private void OnCollisionStay(Collision collision)
    {
        TryPlayImpact(collision);
    }

    // Plays one variation when the dead body hits a supporting surface.
    private void TryPlayImpact(Collision collision)
    {
        if (!waitingForImpact || impactPlayed ||
            audioSource == null ||
            impactClips == null || impactClips.Length == 0)
        {
            return;
        }

        if (collision.relativeVelocity.magnitude < minimumImpactSpeed)
        {
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            if (Vector3.Dot(contact.normal, Vector3.up) < 0.5f)
            {
                continue;
            }

            AudioClip clip =
                impactClips[Random.Range(0, impactClips.Length)];

            if (clip == null)
            {
                return;
            }

            impactPlayed = true;
            waitingForImpact = false;
            audioSource.PlayOneShot(clip, volume);
            return;
        }
    }
}