using UnityEngine;
using Vehicles;

[RequireComponent(typeof(VehicleSeats))]
public class VehicleInteractable : MonoBehaviour, IInteractable
{
    private VehicleSeats seats;

    public string InteractionPrompt =>
        seats != null && !seats.HasOccupant
            ? "E — Enter vehicle"
            : "";

    private void Awake()
    {
        seats = GetComponent<VehicleSeats>();
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (interactor == null || seats.HasOccupant)
            return;

        PlayerVehicleInteraction player =
            interactor.GetComponentInParent<PlayerVehicleInteraction>();

        if (player == null)
            return;

        if (!player.TryEnter(seats))
            interactor.ShowFeedback("Vehicle is unavailable");
    }
}