using NPC;
using UnityEngine;

public class NPCSound : MonoBehaviour
{
    [SerializeField] private NonPlayableCharacter npc;
    [SerializeField] private AudioSource voiceSource;

    [SerializeField] private AudioClip[] neutralClips;
    [SerializeField] private AudioClip[] alarmedClips;

    [SerializeField, Range(0f, 1f)]
    private float voiceVolume = 0.7f;

    [SerializeField, Min(0f)]
    private float reactionCooldown = 1.5f;

    private float nextVoiceTime;
    private bool previousWasAlarmed;
    private int previousNeutralIndex = -1;
    private int previousAlarmedIndex = -1;

    // Subscribes to NPC reactions and death.
    private void OnEnable()
    {
        nextVoiceTime = 0f;
        previousWasAlarmed = false;

        if (npc != null)
        {
            npc.VocalizationRequested += OnVocalizationRequested;
            npc.HasDied += OnNpcDied;
        }
    }

    // Removes listeners and stops the current voice.
    private void OnDisable()
    {
        if (npc != null)
        {
            npc.VocalizationRequested -= OnVocalizationRequested;
            npc.HasDied -= OnNpcDied;
        }

        if (voiceSource != null)
        {
            voiceSource.Stop();
        }
    }

    // Plays a matching voice variation with priority for alarmed reactions.
    private void OnVocalizationRequested(bool alarmed)
    {
        if (npc == null || npc.IsDead ||
            voiceSource == null || Time.timeScale == 0f)
        {
            return;
        }

        bool interruptsNeutral =
            alarmed &&
            voiceSource.isPlaying &&
            !previousWasAlarmed;

        if (!interruptsNeutral &&
            (voiceSource.isPlaying || Time.time < nextVoiceTime))
        {
            return;
        }

        AudioClip clip = alarmed
            ? SelectVariation(alarmedClips, ref previousAlarmedIndex)
            : SelectVariation(neutralClips, ref previousNeutralIndex);

        if (clip == null)
        {
            return;
        }

        voiceSource.Stop();
        voiceSource.PlayOneShot(clip, voiceVolume);

        previousWasAlarmed = alarmed;
        nextVoiceTime = Time.time + clip.length + reactionCooldown;
    }

    // Stops vocalizations when the NPC dies.
    private void OnNpcDied(HitData hitData)
    {
        if (voiceSource != null)
        {
            voiceSource.Stop();
        }
    }

    // Selects a clip without immediately repeating the previous index.
    private AudioClip SelectVariation(
        AudioClip[] clips,
        ref int previousIndex)
    {
        if (clips == null || clips.Length == 0)
        {
            return null;
        }

        int index;

        if (clips.Length == 1)
        {
            index = 0;
        }
        else if (previousIndex < 0 || previousIndex >= clips.Length)
        {
            index = Random.Range(0, clips.Length);
        }
        else
        {
            index = Random.Range(0, clips.Length - 1);

            if (index >= previousIndex)
            {
                index++;
            }
        }

        previousIndex = index;
        return clips[index];
    }
}