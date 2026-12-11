using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// Cosmetic only, no physics: moves the wheel meshes with the suspension,
    /// turns the front wheels and spins all wheels. 
    /// </summary>
    /// 

    //TODO: WHEN POLISHING LEARN TO USE "STEER RAMP"

    [RequireComponent(typeof (VehicleController), typeof(VehicleSuspension))]
    public class WheelVisuals : MonoBehaviour
    {
        [Tooltip("Wheel pivots, same order as the suspension wheel points: FL, FR, RL, RR.")]
        [SerializeField] private Transform[] WheelPivots = new Transform[4];

        [Tooltip("Which wheels turn with steering, normally front wheels")]
        [SerializeField] private bool[] SteeringWheels = { true, true, false, false };

        private VehicleController controller;
        private VehicleSuspension suspension;
        private float spinAngle;
        private float currentSteerAngle;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
            suspension = GetComponent<VehicleSuspension>();
        }

        //---LATEUPDATE RUNS AFTER THE CAR HAS MOVED, SO THE WHEELS DON'T LAG BEHIND---
        private void LateUpdate()
        {
            VehicleConfig cfg = controller.Config;
            if (cfg == null) return;

            //---DISTANCE ROLLED / RADIUS = ROTATION IN RADIANS---
            spinAngle += controller.ForwardSpeed / cfg.wheelRadius * Mathf.Rad2Deg * Time.deltaTime;
            spinAngle %= 360f;

            //---SMOOTHING THE STEERING USING LERP---
            float targetSteerAngle = controller.Steer * cfg.visualSteerAngle;
            float blend = 1f - Mathf.Exp(-cfg.visualSteerResponse * Time.deltaTime);
            currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteerAngle, blend);

            Transform[] points = suspension.WheelPoints;
            VehicleSuspension.WheelState[] wheels = suspension.Wheels;
            int count = Mathf.Min(WheelPivots.Length, points.Length);

            for(int i = 0; i < count; i++)
            {
                Transform pivot = WheelPivots[i];
                Transform point = points[i];
                if (pivot == null || point == null) continue;

                //---WHEEL CENTRE SITS AT THE END OF THE SPRING---
                float springLength = (wheels != null && i < wheels.Length) ? wheels[i].springLength : cfg.restLength;
                pivot.position = point.position - transform.up * springLength;

                //---STEER FIRST (AROUND UP), THEN SPIN (AROUND THE AXLE)---
                float yaw = (i < SteeringWheels.Length && SteeringWheels[i]) ? currentSteerAngle : 0f;
                pivot.rotation = transform.rotation * Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(spinAngle, 0f, 0f);
            } 
        }
    }

}

