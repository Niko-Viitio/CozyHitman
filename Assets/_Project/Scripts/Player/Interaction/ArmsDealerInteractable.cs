using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ArmsDealerInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private DealerMenuUI menu;

    public string InteractionPrompt =>
        menu != null && !menu.IsOpen
            ? "E — Open shop"
            : "";

    // Opens the dealer menu for the interacting player.
    public void Interact(PlayerInteractor interactor)
    {
        if (menu != null)
        {
            menu.Open();
        }
    }
}