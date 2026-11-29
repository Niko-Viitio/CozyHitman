using UnityEngine;

/// <summary>
/// Removes sideways sliding so the car goes where it points.
/// High grip = on rails, low grip = drifty. The handbrake lowers grip for drifts.
/// </summary>


namespace Vehicles
{
    public class VehicleGrip : MonoBehaviour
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
            Vector3 right = transform.right;

            float sidewaysSpeed = Vector3.Dot(rb.linearVelocity, right);

            float Grip = controller.Handbrake ? cfg.handbrakeGrip : cfg.sidewaysGrip;

            float removeGrip = 1 - Mathf.Exp(-Grip * deltaTime);

            rb.AddForce(-right * sidewaysSpeed * removeGrip, ForceMode.VelocityChange);
        }


    }
}
