using NPC;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(NonPlayableCharacter))]
public class ArmsDealerInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private DealerMenuUI menu;

    private NonPlayableCharacter vendor;

    public NonPlayableCharacter Vendor => vendor;

    public bool CanTrade =>
        isActiveAndEnabled &&
        vendor != null &&
        vendor.isActiveAndEnabled &&
        !vendor.IsDead &&
        menu != null;

    public string InteractionPrompt
    {
        get
        {
            if (vendor == null)
            {
                return "";
            }

            if (vendor.IsDead)
            {
                return vendor.InteractionPrompt;
            }

            return CanTrade && !menu.IsOpen
                ? "E — Open shop"
                : "";
        }
    }

    // Caches the NPC that owns this shop interaction.
    private void Awake()
    {
        vendor = GetComponent<NonPlayableCharacter>();
    }

    // Opens a living vendor's shop or forwards dead-NPC looting.
    public void Interact(PlayerInteractor interactor)
    {
        if (vendor == null || interactor == null)
        {
            return;
        }

        if (vendor.IsDead)
        {
            vendor.Interact(interactor);
            return;
        }

        if (CanTrade)
        {
            menu.Open(this);
        }
    }
}