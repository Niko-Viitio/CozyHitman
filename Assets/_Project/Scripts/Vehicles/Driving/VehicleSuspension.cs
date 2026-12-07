using UnityEngine;

namespace Vehicles
{
    public class VehicleSuspension : MonoBehaviour
    {
        [Tooltip("Empty child objects where each spring starts. Order: FL, FR, RL, RR.")]
        [SerializeField] private Transform[] wheelPoints = new Transform[4];

        [Tooltip("Layers the wheels can stand on. Untick Vehicle!")]
        [SerializeField] private LayerMask groundMask = ~0;

        //---KEEPING TRACK OF THE WHEELS STATE
        public struct WheelState
        {
            public bool grounded;
            public float springLength;
            public Vector3 contactPoint;
            public Vector3 contactNormal;
        }

        public Transform[] WheelPoints => wheelPoints;
        public WheelState[] Wheels { get; private set; }
        public int GroundedWheelCount { get; private set; }

        private VehicleController controller;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
            Wheels = new WheelState[WheelPoints.Length];
        }

        public void Tick(float deltaTime)
        {
            VehicleConfig cfg = controller.Config;
            Rigidbody rb = controller.Rb;
            Vector3 up = transform.up; //---DIRECTION OF THE FORCE IS UP --- RAYS IS DOWN SO -UP
            float rayLength = cfg.restLength + cfg.wheelRadius; //---HOW FAR THE WHEEL CAN REACH

            GroundedWheelCount = 0; //---NO WHEELS ON THE GROUND BY DEFAULT

            for (int i = 0; i < wheelPoints.Length; i++) //GOING THROUGH ALL OF THE WHEELS TO SET THE SUSPENSION FORCE
            {
                Transform point = wheelPoints[i];
                if (point == null) continue;

                //---CHECKING IF THE SUSPENSION RAY HITS GROUND
                if (Physics.Raycast(point.position, -up, out RaycastHit hit, rayLength, groundMask, QueryTriggerInteraction.Ignore))
                {
                    //---CALCULATING THE FORCE UPWARDS TO MAKE THE SUSPENSION AGAINST GRAVITY
                    float springLength = hit.distance - cfg.wheelRadius;
                    float compression = cfg.restLength - springLength;

                    float springVelocity = Vector3.Dot(rb.GetPointVelocity(point.position), up);
                    float force = compression * cfg.springStrength - springVelocity * cfg.damperStrength;

                    force = Mathf.Max(force, 0f); //---ONLY POSTIVE VALUES

                    rb.AddForceAtPosition(force * up, point.position); //ADDING THE FORCE TO THE WHEEL POINT

                    //---SETTING THE NEW WHEEL STATE
                    Wheels[i] = new WheelState
                    {
                        grounded = true,
                        springLength = Mathf.Max(springLength, 0f),
                        contactPoint = hit.point,
                        contactNormal = hit.normal
                    };

                    //---INCREASING THE WHEELS ON GROUND INDEX
                    GroundedWheelCount++;
                }
                else
                {
                    //---WHEEL DOESNT TOUCH GROUND -- SET NEW STATE
                    Wheels[i] = new WheelState
                    {
                        grounded = false,
                        springLength = cfg.restLength
                    };
                }
            }

        }

        private void OnDrawGizmosSelected()
        {

#if UNITY_EDITOR

            if (wheelPoints == null || !TryGetComponent(out VehicleController v) || v.Config == null) return;

            VehicleConfig cfg = v.Config;
            Vector3 up = transform.up;

            for (int i = 0; i < wheelPoints.Length; i++)
            {
                Transform point = wheelPoints[i];
                if (point == null) continue;

                //---SETTING LOCAL VARIABLES FOR CHECKING AND DRAWING THE WHEEL STATE---
                bool hasState = Application.isPlaying && Wheels != null && i < Wheels.Length;
                bool grounded = hasState && Wheels[i].grounded;
                float length = hasState ? Wheels[i].springLength : cfg.restLength;

                Vector3 top = point.position;
                Vector3 wheelCentre = top - up * length;
                Vector3 rayEnd = top - up * (cfg.restLength + cfg.wheelRadius);

                //---DOTTED LINE FOR HOW FAR THE RAY EXTENDS---
                UnityEditor.Handles.color = new Color(1f, 0.6f, 0f, 0.5f);
                UnityEditor.Handles.DrawDottedLine(top, rayEnd, 3f);

                //---SPRING ON AIR = YELLOW, GROUNDED = GREEN---
                UnityEditor.Handles.color = grounded ? Color.green : Color.yellow;
                UnityEditor.Handles.DrawAAPolyLine(6f, top, wheelCentre);

                //---WHEEL ARC---
                UnityEditor.Handles.DrawWireDisc(wheelCentre, transform.right, cfg.wheelRadius, 3f);

                //TOP POINT
                UnityEditor.Handles.SphereHandleCap(0, top, Quaternion.identity, 0.08f, EventType.Repaint);

                //---RED CONTACT POINT---
                if (grounded)
                {
                    UnityEditor.Handles.color = Color.red;
                    UnityEditor.Handles.SphereHandleCap(0, Wheels[i].contactPoint, Quaternion.identity, 0.12f, EventType.Repaint);
                }
            }

#endif

        }
    }

}