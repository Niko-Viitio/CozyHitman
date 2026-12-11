using UnityEngine;
/// <summary>
/// Accelerating, braking, reversing and coasting.
/// Pushes the car along its forward axis.
/// </summary>

namespace Vehicles
{
    public class VehicleDrive : MonoBehaviour
    {
        private VehicleController controller;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
        }
    
        public void Tick(float deltaTime)
        {
            //---GETTING THE VEHICLE PROPERTIES---
            VehicleConfig cfg = controller.Config;
            float throttle = controller.Throttle;
            float speed = controller.ForwardSpeed;
            float absSpeed = Mathf.Abs(speed);

            //---CALCULATING ACCELERATION DEPENDING ON THE SITUATION---
            float acceleration;

            if(Mathf.Abs(throttle) < 0.01f)
            {
                //---NO INPUT, COASTS THEN STOPS, DOESNT GO UNDER ZERO---
                float deceleration = controller.Handbrake ? cfg.handbrakeDeceleration : cfg.coastDeceleration;
                acceleration = -Mathf.Sign(speed) * Mathf.Min(deceleration, absSpeed / deltaTime);
            }
            else if (speed * throttle < 0f && absSpeed > 0.5f)
            {
                //---BRAKING FROM DRIVING OPPOSITE DIRECTION---
                acceleration = -Mathf.Sign(speed) * Mathf.Min(cfg.brakeDeceleration * Mathf.Abs(throttle), absSpeed / deltaTime);
            }
            else if (throttle > 0f)
            {
                //---DRIVIG FORWARD, THE ACCELERATION FADES AS IT INCREASES---
                float t = Mathf.Clamp01(speed / cfg.maxSpeed);
                float curveFactor = cfg.accelerationBySpeed.length > 0 ? cfg.accelerationBySpeed.Evaluate(t) : 1f;
                acceleration = speed >= cfg.maxSpeed ? 0f : throttle * cfg.acceleration * curveFactor;
            }
            else
            {
                //---REVERSING, HALF THE STRENGTH---
                float t = Mathf.Clamp01(-speed / cfg.maxReverseSpeed);
                acceleration = throttle * cfg.acceleration * 0.5f * (1f -t);
            }

            //---ADDING THE ACCELERATION TO THE RIGIDBODY---
            controller.Rb.AddForce(transform.forward * acceleration, ForceMode.Acceleration);
        }
    }
}

