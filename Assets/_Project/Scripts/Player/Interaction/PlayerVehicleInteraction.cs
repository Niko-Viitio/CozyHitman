using UnityEngine;
using UnityEngine.InputSystem;
using Vehicles;

[RequireComponent(typeof(PlayerVehicleOccupant))]
public class PlayerVehicleInteraction : MonoBehaviour
{
    private PlayerVehicleOccupant occupant;
    private VehicleSeats currentVehicle;
    private int enteredFrame;

    private InputAction seatSwitchAction;

    private void Awake()
    {
        occupant = GetComponent<PlayerVehicleOccupant>();
        seatSwitchAction = InputSystem.actions.FindAction("Vehicle/SwitchSeat", true);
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

    private void OnEnable()
    {
        seatSwitchAction.Enable();
    }

    private void OnDisable()
    {
        seatSwitchAction.Disable();
    }

    private void Update()
    {
        if (!occupant.IsSeated || currentVehicle == null ||
            Time.timeScale == 0f || Time.frameCount == enteredFrame)
        {
            return;
        }

        if (seatSwitchAction.WasPressedThisFrame())
        {
            currentVehicle.SwitchSeats();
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