using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// The car's brain: owns the shared data and runs
    /// the vehicle parts in a fixed order.
    /// </summary>

    //---COMPONENTS---
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(VehicleSuspension), typeof(VehicleDrive), typeof(VehicleSteering))]
    [RequireComponent(typeof(VehicleGrip), typeof(VehicleParking))]

    public class VehicleController : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private VehicleConfig config;

        [Header("Debug")]
        [SerializeField] private bool ShowDebug = true;

        //---REFERENCES---
        public VehicleConfig Config => config;
        public Rigidbody Rb { get; private set; }
        public IVehicleInput InputSource { get; private set; }

        //---PUBLIC PROPERTIES---
        public float ForwardSpeed { get; private set; }
        public float SideWaySpeed { get; private set; }
        public float Speed01 => Mathf.Clamp01(Mathf.Abs(ForwardSpeed) / Config.maxSpeed);
        public bool IsGrounded => suspension.GroundedWheelCount > 0;

        public float Throttle => InputSource != null ? InputSource.Throttle : 0.0f;
        public float Steer => InputSource != null ? InputSource.Steer : 0.0f;
        public bool Handbrake => InputSource != null && InputSource.Handbrake;

        private VehicleSuspension suspension;
        private VehicleDrive drive;
        private VehicleSteering steering;
        private VehicleGrip grip;
        private VehicleParking parking;

        private void Awake()
        {
            Rb = GetComponent<Rigidbody>();
            Rb.interpolation = RigidbodyInterpolation.Interpolate; //---SMOOTHS MOVEMENT BETWEEN PHYSICS STEPS---
            InputSource = GetComponent<IVehicleInput>(); //---ANY IVEHICLEINPUT (PLAYER, AI...) CAN DRIVE---
            suspension = GetComponent<VehicleSuspension>();
            drive = GetComponent<VehicleDrive>();
            steering = GetComponent<VehicleSteering>();
            grip = GetComponent<VehicleGrip>();
            parking = GetComponent<VehicleParking>();

            if (config == null)
            {
                Debug.LogError($"{name}: no VehicleConfig assigned.", this);
                enabled = false;
                return;
            }

            if (InputSource == null)
                Debug.LogWarning($"{name}: no IVehicleInput component found. The car won't respond.", this);
        }

        public void SetInputSource(IVehicleInput source)
        {
            InputSource = source;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            //---SPLITTING VELOCITY INTO ALONG THE NOSE AND ACROSS THE CAR---
            ForwardSpeed = Vector3.Dot(Rb.linearVelocity, transform.forward); 
            SideWaySpeed = Vector3.Dot(Rb.linearVelocity, transform.right); 

            //---APPLYING ALL THE FORCES IN FIXED UPDATE CAUSE IT IS FOR PHYSICS---
            suspension.Tick(dt);

            //---NO DRIVING, STEERING OR GRIP IN THE AIR---
            if (!IsGrounded) return;

            //---STEERING BEFORE GRIP, SO GRIP ALIGNS THE VELOCITY WITH THE NEW HEADING---
            drive.Tick(dt);
            steering.Tick(dt);
            grip.Tick(dt);
            parking.Tick(dt);
        }

        //---DEBUG TEXT IN THE GAME VIEW WHILE PLAYING---
        private void OnGUI()
        {
            if (!ShowDebug) return;

            //---FORWARD SPEED---
            GUI.Label(new Rect(10, 10, 500, 25), $"Speed: {ForwardSpeed:0.0} m/s ({ForwardSpeed * 3.6f:0} km/h) — {Speed01:P0} of max");
            //---SUSPENSION---
            GUI.Label(new Rect(10, 35, 500, 25), $"Grounded wheels: {suspension.GroundedWheelCount}/4");
            //---VEHICLE INPUT---
            GUI.Label(new Rect(10, 60, 500, 25), $"Input: throttle {Throttle:0.00}  steer {Steer:0.00}  handbrake {Handbrake}");
            //---STEERING---
            GUI.Label(new Rect(10, 85, 500, 25), $"Sideways: {SideWaySpeed:0.0} m/s");
            //---PARKING---
            GUI.Label(new Rect(10, 110, 500, 25), $"Parked: {parking.IsParked}");
        }

        private void OnDrawGizmos()
        {
            //---BLUE LINE IS FORWARD---
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, transform.forward * 3f);

            //---RED LINE IS TO THE RIGHt---
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, transform.right * 1.5f);
        }

    }
}


