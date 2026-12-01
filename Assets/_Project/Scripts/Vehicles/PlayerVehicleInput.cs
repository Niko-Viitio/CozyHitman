using UnityEngine;
using UnityEngine.InputSystem;

namespace Vehicles
{
    /// <summary>
    /// Reads the player's driving input from the Vehicle action map.
    /// See Docs/input-system.md.
    /// </summary>

    public class PlayerVehicleInput : MonoBehaviour, IVehicleInput
    {
        private InputAction throttleAction;
        private InputAction steerAction;
        private InputAction handbrakeAction;

        public float Throttle => throttleAction.ReadValue<float>();
        public float Steer => steerAction.ReadValue<float>();
        public bool Handbrake => handbrakeAction.IsPressed();

        private void Awake()
        {
            //---MAP-QUALIFIED NAMES, SO WE NEVER GET ANOTHER MAP'S ACTION---
            //---TRUE = CLEAR ERROR IF THE NAME IS WRONG, INSTEAD OF A NULL LATER---
            throttleAction = InputSystem.actions.FindAction("Vehicle/Throttle", true);
            steerAction = InputSystem.actions.FindAction("Vehicle/Steer", true);
            handbrakeAction = InputSystem.actions.FindAction("Vehicle/Handbrake", true);
        }

        //---ACTIONS ONLY GIVE VALUES WHILE ENABLED---
        private void OnEnable()
        {
            throttleAction.Enable();
            steerAction.Enable();
            handbrakeAction.Enable();
        }

        private void OnDisable()
        {
            throttleAction.Disable();
            steerAction.Disable();
            handbrakeAction.Disable();
        }
    }
}
