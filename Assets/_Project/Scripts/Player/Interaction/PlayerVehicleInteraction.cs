using UnityEngine;
using UnityEngine.InputSystem;
using Vehicles;

[RequireComponent(typeof(PlayerVehicleOccupant))]
public class PlayerVehicleInteraction : MonoBehaviour
{
    private PlayerVehicleOccupant occupant;
    private VehicleSeats currentVehicle;
    private int enteredFrame;
    private int enabledFrame;

    private InputAction seatSwitchAction;
    private InputAction exitVehicleAction;

    private void Awake()
    {
        occupant = GetComponent<PlayerVehicleOccupant>();

        seatSwitchAction =
            InputSystem.actions.FindAction("Vehicle/SwitchSeat", true);

        exitVehicleAction =
            InputSystem.actions.FindAction("Vehicle/ExitVehicle", true);
    }

    private void OnEnable()
    {
        enabledFrame = Time.frameCount;

        seatSwitchAction.Enable();
        exitVehicleAction.Enable();
    }

    private void OnDisable()
    {
        seatSwitchAction.Disable();
        exitVehicleAction.Disable();
    }

    public bool TryEnter(VehicleSeats vehicle)
    {
        if (!isActiveAndEnabled || vehicle == null || occupant.IsSeated)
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
            Time.timeScale == 0f ||
            Time.frameCount == enteredFrame ||
            Time.frameCount == enabledFrame)
        {
            return;
        }

        if (seatSwitchAction.enabled &&
            seatSwitchAction.WasPressedThisFrame())
        {
            currentVehicle.SwitchSeats();
        }

        if (exitVehicleAction.enabled &&
            exitVehicleAction.WasPressedThisFrame())
        {
            currentVehicle.Exit();

            if (!occupant.IsSeated)
                currentVehicle = null;
        }
    }
}