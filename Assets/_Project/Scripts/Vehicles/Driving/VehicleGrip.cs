using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// Removes sideways sliding so the car goes where it points.
    /// High grip = on rails, low grip = drifty. The handbrake lowers grip for drifts.
    /// </summary>

    public class VehicleGrip : MonoBehaviour
    {
        private VehicleController controller;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
        }

        /// <summary>Called by VehicleController every physics step while grounded, after steering.</summary>
        public void Tick(float deltaTime)
        {
            VehicleConfig cfg = controller.Config;  
            Rigidbody rb = controller.Rb;
            Vector3 right = transform.right;

            //---SIDEWAYS PART OF THE VELOCITY, POSITIVE = SLIDING RIGHT---
            float sidewaysSpeed = Vector3.Dot(rb.linearVelocity, right);

            //---HANDBRAKE LOWERS GRIP FOR DRIFTING, BUT ONLY WHILE MOVING, SO A STANDING CAR DOESN'T SLIDE---
            bool handbrakeSlide = controller.Handbrake && Mathf.Abs(controller.ForwardSpeed) > cfg.handbrakeMinSpeed;
            float Grip = handbrakeSlide ? cfg.handbrakeGrip : cfg.sidewaysGrip;

            //---GRIP PER SECOND TO FRACTION REMOVED THIS STEP---
            float removeGrip = 1 - Mathf.Exp(-Grip * deltaTime);

            //---PUSHING AGAINST THE SLIDE---
            rb.AddForce(-right * sidewaysSpeed * removeGrip, ForceMode.VelocityChange);
        }


    }
}
