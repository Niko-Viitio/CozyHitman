using UnityEngine;

public class VehicleSuspension : MonoBehaviour
{
    [Tooltip("Empty child objects where each spring starts. Order: FL, FR, RL, RR.")]
    [SerializeField] private Transform[] wheelPoints = new Transform[4];

    [Tooltip("Layers the wheels can stand on. Untick Vehicle!")]
    [SerializeField] private LayerMask groundMask = ~0;

    public struct WheelState
    {
        public bool grounded;
        public float springLength;
        public Vector3 contactPoint;
        public Vector3 contactNormal;
    }

    public Transform[] WheelPoints => wheelPoints;
    public WheelState[] Wheels {  get; private set; }
    public int GroundedWheelCount {  get; private set; }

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
        Vector3 up = transform.up;
        float rayLength = cfg.restLength + cfg.wheelRadius;

        GroundedWheelCount = 0; 

        for (int i = 0; i < wheelPoints.Length; i++)
        {
            Transform point = wheelPoints[i];
            if (point == null) continue;

            if (Physics.Raycast(point.position, -up, out RaycastHit hit, rayLength, groundMask, QueryTriggerInteraction.Ignore))
            {
                float springLength = hit.distance - cfg.wheelRadius;
                float compression = cfg.restLength - springLength;

                float springVelocity = Vector3.Dot(rb.GetPointVelocity(point.position), up);
                float force = compression * cfg.springStrength - springVelocity * cfg.damperStrength;

                force = Mathf.Max(force, 0f);

                rb.AddForceAtPosition(force * up, point.position);

                Wheels[i] = new WheelState
                {
                    grounded = true,
                    springLength = Mathf.Max(springLength, 0f),
                    contactPoint = hit.point,
                    contactNormal = hit.normal
                };

                GroundedWheelCount++;
            }
            else 
            {
                Wheels[i] = new WheelState { grounded = false, springLength = cfg.restLength };
            }
        }

    }

    private void OnDrawGizmosSelected()
    {
        if (wheelPoints == null || !TryGetComponent(out VehicleController v) || v.Config == null) return;

        for (int i = 0; i < wheelPoints.Length; i++)
        {
            Transform point = wheelPoints[i];
            if (point == null) continue;

            bool hasState = Application.isPlaying && Wheels != null && i < Wheels.Length;
            float length = hasState ? Wheels[i].springLength : v.Config.restLength;
            bool grounded = hasState && Wheels[i].grounded;

            Vector3 wheelCentre = point.position - transform.up * length;
            Gizmos.color = grounded ? Color.green : Color.yellow;
            Gizmos.DrawLine(point.position, wheelCentre);
            Gizmos.DrawWireSphere(wheelCentre, v.Config.wheelRadius);
        }
    }

}
