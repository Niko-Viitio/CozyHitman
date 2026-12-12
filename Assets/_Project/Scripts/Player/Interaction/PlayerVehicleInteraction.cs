using UnityEngine;
using UnityEngine.InputSystem;
using Vehicles;

[RequireComponent(typeof(PlayerVehicleOccupant))]
public class PlayerVehicleInteraction : MonoBehaviour
{
    private PlayerVehicleOccupant occupant;
    private VehicleSeats currentVehicle;
    private int enteredFrame;

    private void Awake()
    {
        occupant = GetComponent<PlayerVehicleOccupant>();
    }

    public bool TryEnter(VehicleSeats vehicle)
    {
        if (vehicle == null || occupant.IsSeated)
            return false;

        if (!vehicle.TryEnter(occupant))
            return false;

        currentVehicle = vehicle;
        enteredFrame = Time.frameCount;
        return true;
    }

    private void Update()
    {
        if (!occupant.IsSeated || currentVehicle == null ||
            Time.timeScale == 0f || Time.frameCount == enteredFrame)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            currentVehicle.Exit();

            if (!occupant.IsSeated)
                currentVehicle = null;
        }
    }
}