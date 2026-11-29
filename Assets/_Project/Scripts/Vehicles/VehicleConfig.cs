using UnityEngine;

[CreateAssetMenu(fileName = "VehicleConfig", menuName = "Scriptable Objects/VehicleConfig")]
public class VehicleConfig : ScriptableObject
{
    [Header("Engine")]
    [Tooltip("Top speed forward in m/s. 30 m/s = 108 km/h.")]
    [Min(0.1f)] public float maxSpeed = 30f;

    [Header("Suspension")]
    [Tooltip("Spring length at rest (m): from the wheel point down to the wheel centre.")]
    [Min(0f)] public float restLength = 0.4f;

    [Tooltip("Wheel radius (m).")]
    [Min(0.01f)] public float wheelRadius = 0.35f;

    [Tooltip("Spring stiffness per wheel, in newtons per metre of compression.")]
    [Min(0f)] public float springStrength = 30000f;

    [Tooltip("Damping per wheel, in newtons per m/s. Stops bouncing.")]
    [Min(0f)] public float damperStrength = 2500f;

    [Header("Acceleration")]
    [Tooltip("Acceleration at full throttle from standstill (m/s²).")]
    [Min(0f)] public float acceleration = 12f;

    [Tooltip("Top speed in reverse (m/s).")]
    [Min(0.1f)] public float maxReverseSpeed = 8f;

    [Tooltip("Deceleration when pressing against the direction of travel (m/s²).")]
    [Min(0f)] public float brakeDeceleration = 25f;

    [Tooltip("How quickly the car slows down with no throttle (m/s²).")]
    [Min(0f)] public float coastDeceleration = 3f;

    [Tooltip("Acceleration multiplier. X = speed / maxSpeed (0..1), Y = multiplier (0..1).")]
    public AnimationCurve accelerationBySpeed = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

}
