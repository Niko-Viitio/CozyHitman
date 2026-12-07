using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// Arcade style steering: sets how fast the car turns (yaw) directly,
    /// instead of simulating tyres. 
    /// </summary>
    
    public class VehicleSteering : MonoBehaviour
    {
        private VehicleController controller;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
        }

        /// <summary>Called by VehicleController every physics step while grounded.</summary>
        public void Tick(float deltaTime)
        {
            VehicleConfig cfg = controller.Config;
            Rigidbody rb = controller.Rb;
            float speed = controller.ForwardSpeed;

            //---NO TURNING ON THE SPOT, STEERING FADES IN UP TO FULL STEER SPEED---
            float lowSpeedFade = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(cfg.fullSteerSpeed, 0.01f));

            //---STEERING IS MIRRORED WHEN REVERSING---
            float Direction = speed >= 0f ? 1f : -1f;

            //---TARGET TURNING SPEED IN RADIANS PER SECOND---
            float targetYawRate = controller.Steer * cfg.turnRate * cfg.turnRateBySpeed.Evaluate(controller.Speed01) * lowSpeedFade * Direction *Mathf.Deg2Rad;

            //---ROTATION SPEED TO LOCAL SPACE, .Y IS THE CAR'S OWN TURNING AXIS---
            Vector3 localAngular = transform.InverseTransformDirection(rb.angularVelocity);

            //---SMOOTHLY TURN TOWARDS THE TARGET, SAME FOR ANY TIMESTEP---
            float blend = 1f - Mathf.Exp(-cfg.steerResponse * deltaTime);

            //---SETTING THE ROTATION---
            localAngular.y = Mathf.Lerp(localAngular.y, targetYawRate, blend);

            //---BACK TO WORLD SPACE FOR THE RIGIDBODY---
            rb.angularVelocity = transform.TransformDirection(localAngular);
        }
    }

}
