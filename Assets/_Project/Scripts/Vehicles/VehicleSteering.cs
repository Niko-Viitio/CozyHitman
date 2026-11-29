using UnityEngine;

/// <summary>
/// Arcade steering: sets how fast the car turns (yaw) directly,
/// instead of simulating tyres. Predictable and easy to tune.
/// </summary>

namespace Vehicles
{
    public class VehicleSteering : MonoBehaviour
    {
        private VehicleController controller;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
        }

        public void Tick(float deltaTime)
        {
            VehicleConfig cfg = controller.Config;
            Rigidbody rb = controller.Rb;
            float speed = controller.ForwardSpeed;

            float lowSpeedFade = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(cfg.fullSteerSpeed, 0.01f));
    
            float Direction = speed >= 0f ? 1f : -1f;

            float targetYawRate = controller.Steer * cfg.turnRate * cfg.turnRateBySpeed.Evaluate(controller.Speed01) * lowSpeedFade * Direction *Mathf.Deg2Rad;
    
            Vector3 localAngular = transform.InverseTransformDirection(rb.angularVelocity);
            float blend = 1f - Mathf.Exp(-cfg.steerResponse * deltaTime);
            localAngular.y = Mathf.Lerp(localAngular.y, targetYawRate, blend);
            rb.angularVelocity = transform.TransformDirection(localAngular);
        }
    }

}
