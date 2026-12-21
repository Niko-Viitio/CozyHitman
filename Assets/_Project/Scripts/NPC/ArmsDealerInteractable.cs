using NPC;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(NonPlayableCharacter))]
public class ArmsDealerInteractable : MonoBehaviour
{
    [SerializeField] private DealerMenuUI menu;

    private NonPlayableCharacter npc;

    public NonPlayableCharacter NPC => npc;

    public bool CanTrade =>
        isActiveAndEnabled &&
        npc != null &&
        npc.isActiveAndEnabled &&
        !npc.IsDead &&
        menu != null;

    public string InteractionPrompt =>
        CanTrade && !menu.IsOpen
            ? "E — Open shop"
            : "";

    // Caches the NPC that owns the shop.
    private void Awake()
    {
        npc = GetComponent<NonPlayableCharacter>();
    }

    // Opens the shop when the NPC is available for trading.
    public void Interact(PlayerInteractor interactor)
    {
        if (interactor == null || !CanTrade)
        {
            return;
        }

        menu.Open(this);
    }
}