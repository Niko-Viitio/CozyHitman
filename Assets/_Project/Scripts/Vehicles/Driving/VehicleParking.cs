using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// When throttle and car movement are zero, vehicle automatically goes into parking mode
    /// Prevents from moving unnecessarily. 
    /// </summary>
    public class VehicleParking : MonoBehaviour
    {
        private VehicleController controller;
        private float stillTimer;

        public bool IsParked {  get; private set; }

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
        }

        /// <summary>Called by VehicleController every physics step while grounded, after grip.</summary>
        public void Tick(float deltaTime)
        {
            VehicleConfig cfg = controller.Config;
            Rigidbody rb = controller.Rb;

            //---ONLY THE MOVEMENT ALONG THE GROUND, NOT THE SUSPENSION GOING UP AND DOWN---
            Vector3 planarVelocity = Vector3.ProjectOnPlane(rb.linearVelocity, transform.up);
            float planarSpeed = planarVelocity.magnitude;

            //---THROTTLE, OR GETTING HIT HARD, RELEASES PARK MODE AT ONCE---
            if (Mathf.Abs(controller.Throttle) > 0.01f || planarSpeed > cfg.parkReleaseSpeed)
            {
                IsParked = false;
                stillTimer = 0f;
                return;
            }

            //---COUNT HOW LONG THE CAR HAS BEEN (NEARLY) STILL---
            if (!IsParked)
            {
                stillTimer = planarSpeed < cfg.parkSpeedThreshold ? stillTimer + deltaTime : 0f;

                if(stillTimer >= cfg.parkDelay)
                {
                    IsParked = true; 
                }
            }

            //---WHILE PARKED, CANCEL ANY CREEPING ALONG THE GROUND---
            if (IsParked)
            {
                rb.AddForce(-planarVelocity, ForceMode.VelocityChange);
            }
        }
    }
}


