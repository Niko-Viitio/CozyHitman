using UnityEngine;

public class WeaponAttackSound : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private AudioSource audioSource;

    [SerializeField, Range(0f, 1f)]
    private float attackVolume = 0.7f;

    [SerializeField, Range(0f, 1f)]
    private float impactVolume = 0.7f;

    private InventoryItemWeapon selectedWeapon;
    private int previousAttackIndex = -1;
    private int previousImpactIndex = -1;

    // Tracks the selected item and its completed attacks.
    private void OnEnable()
    {
        if (inventory == null)
        {
            return;
        }

        inventory.SelectedItemChanged += OnSelectedItemChanged;
        OnSelectedItemChanged(inventory.SelectedItem);
    }

    // Removes inventory and weapon listeners.
    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.SelectedItemChanged -= OnSelectedItemChanged;
        }

        UnsubscribeWeapon();
    }

    // Switches audio subscriptions when the selected item changes.
    private void OnSelectedItemChanged(InventoryItem item)
    {
        UnsubscribeWeapon();

        selectedWeapon = item as InventoryItemWeapon;
        previousAttackIndex = -1;
        previousImpactIndex = -1;

        if (selectedWeapon != null)
        {
            selectedWeapon.AttackResolved += OnAttackResolved;
        }
    }

    // Removes the previous weapon's attack listener.
    private void UnsubscribeWeapon()
    {
        if (selectedWeapon != null)
        {
            selectedWeapon.AttackResolved -= OnAttackResolved;
            selectedWeapon = null;
        }
    }

    // Plays attack feedback and impact feedback for damaged targets.
    private void OnAttackResolved(AttackResults results)
    {
        if (audioSource == null || selectedWeapon == null)
        {
            return;
        }

        SOInventoryItemWeapon asset = selectedWeapon.Asset;

        if (asset == null)
        {
            return;
        }

        PlayVariation(
            asset.AttackClips,
            attackVolume,
            ref previousAttackIndex);

        if (results != null &&
            results.hitObjects != null &&
            results.hitObjects.Count > 0)
        {
            PlayVariation(
                asset.ImpactClips,
                impactVolume,
                ref previousImpactIndex);
        }
    }

    // Plays a random variation without immediately repeating its index.
    private void PlayVariation(
        AudioClip[] clips,
        float volume,
        ref int previousIndex)
    {
        if (clips == null || clips.Length == 0)
        {
            return;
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

        if (clips[index] != null)
        {
            audioSource.PlayOneShot(clips[index], volume);
        }
    }
}