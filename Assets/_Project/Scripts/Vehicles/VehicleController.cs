using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
[RequireComponent(typeof(VehicleSuspension))]
public class VehicleController : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private VehicleConfig config;
    private VehicleSuspension suspension;

    [Header("Debug")]
    [SerializeField] private bool ShowDebug = true;

    public VehicleConfig Config => config;
    public Rigidbody Rb { get; private set; }
    public float ForwardSpeed {  get; private set; }
    public float Speed01 => Mathf.Clamp01(Mathf.Abs(ForwardSpeed) / Config.maxSpeed);
    public bool IsGrounded => suspension.GroundedWheelCount > 0;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        Rb.interpolation = RigidbodyInterpolation.Interpolate;
        suspension = GetComponent<VehicleSuspension>();

        if (config == null)
        {
            Debug.LogError($"{name}: no ArcadeVehicleConfig assigned.", this);
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        ForwardSpeed = Vector3.Dot(Rb.linearVelocity, transform.forward);

        suspension.Tick(dt);
    }

    private void OnGUI()
    {
        if (!ShowDebug) return;
        GUI.Label(new Rect(10, 10, 500, 25), $"Speed: {ForwardSpeed:0.0} m/s ({ForwardSpeed * 3.6f:0} km/h) — {Speed01:P0} of max");

        GUI.Label(new Rect(10, 35, 500, 25), $"Grounded wheels: {suspension.GroundedWheelCount}/4");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 3f);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.right * 1.5f);
    }

}
