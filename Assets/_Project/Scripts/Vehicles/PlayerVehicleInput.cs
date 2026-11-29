using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Keyboard: W/S or arrows = throttle, A/D = steer, Space = handbrake.
/// </summary>

namespace Vehicles
{
    public class PlayerVehicleInput : MonoBehaviour, IVehicleInput
    {
        public float Throttle { get; private set; }
        public float Steer { get; private set; }
        public bool Handbrake { get; private set; }

        private void Update()
        {
            float throttle = 0f;
            float steer = 0f;
            bool bHandbrake = false;

            Keyboard Kb = Keyboard.current;
            if (Kb == null) return;

            if (Kb.wKey.isPressed) throttle += 1;
            if (Kb.sKey.isPressed) throttle -= 1;
            if (Kb.dKey.isPressed) steer += 1;
            if (Kb.aKey.isPressed) steer -= 1;
            bHandbrake |= Kb.spaceKey.isPressed;

            Throttle = Mathf.Clamp(throttle, -1f, 1f);
            Steer = Mathf.Clamp(steer, -1f, 1f);
            Handbrake = bHandbrake;
        }
    }
}
