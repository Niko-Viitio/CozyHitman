using UnityEngine;

namespace Vehicles
{
    [CreateAssetMenu(fileName = "VehicleConfig", menuName = "Scriptable Objects/VehicleConfig")]
    public class VehicleConfig : ScriptableObject
    {
        [Header("Engine")]
        [Tooltip("Top speed forward in m/s. 30 m/s = 108 km/h.")]
        [Min(0.1f)] public float maxSpeed = 30f;

        [Tooltip("Acceleration at full throttle from standstill (m/s²).")]
        [Min(0f)] public float acceleration = 12f;

        [Tooltip("Top speed in reverse (m/s).")]
        [Min(0.1f)] public float maxReverseSpeed = 8f;

        [Tooltip("Deceleration when pressing against the direction of travel (m/s²).")]
        [Min(0f)] public float brakeDeceleration = 25f;

        [Tooltip("How quickly the handbrake stops the car when there's no throttle (m/s²).")]
        [Min(0f)] public float handbrakeDeceleration = 15f;

        [Tooltip("How quickly the car slows down with no throttle (m/s²).")]
        [Min(0f)] public float coastDeceleration = 3f;

        [Tooltip("Acceleration multiplier. X = speed / maxSpeed (0..1), Y = multiplier (0..1).")]
        public AnimationCurve accelerationBySpeed = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        [Header("Steering")]
        [Tooltip("Maximum turning speed (degrees per second).")]
        [Min(0f)] public float turnRate = 120f;

        [Tooltip("Turn rate multiplier. X = speed / maxSpeed (0..1), Y = multiplier.")]
        public AnimationCurve turnRateBySpeed = AnimationCurve.Linear(0f, 1f, 1f, 0.5f);

        [Tooltip("Below this speed (m/s) steering fades out, so the car can't spin on the spot.")]
        [Min(0.01f)] public float fullSteerSpeed = 4f;

        [Tooltip("How quickly turning reaches its target. Higher = snappier.")]
        [Min(0f)] public float steerResponse = 8f;

        [Tooltip("Visual only: front wheel angle at full steering (degrees).")]
        [Range(0f, 45f)] public float visualSteerAngle = 30f;

        [Tooltip("Visual only: how quickly the front wheels turn. Higher = snappier.")]
        [Min(0f)] public float visualSteerResponse = 10f;

        [Header("Grip")]
        [Tooltip("How quickly sideways sliding is removed (per second). Higher = more grip.")]
        [Min(0f)] public float sidewaysGrip = 12f;

        [Tooltip("Sideways grip while the handbrake is held. Lower = longer drifts.")]
        [Min(0f)] public float handbrakeGrip = 1.5f;

        [Tooltip("Below this speed (m/s) the handbrake doesn't lower grip, so a standing car doesn't slide.")]
        [Min(0f)] public float handbrakeMinSpeed = 3f;

        [Header("Suspension")]
        [Tooltip("Spring length at rest (m): from the wheel point down to the wheel centre.")]
        [Min(0f)] public float restLength = 0.4f;

        [Tooltip("Wheel radius (m).")]
        [Min(0.01f)] public float wheelRadius = 0.35f;

        [Tooltip("Spring stiffness per wheel, in newtons per metre of compression.")]
        [Min(0f)] public float springStrength = 30000f;

        [Tooltip("Damping per wheel, in newtons per m/s. Stops bouncing.")]
        [Min(0f)] public float damperStrength = 2500f;

        [Header("Parking")]
        [Tooltip("Seconds of standing still (no throttle) before park mode holds the car.")]
        [Min(0f)] public float parkDelay = 1f;

        [Tooltip("Below this speed (m/s) the car counts as standing still.")]
        [Min(0f)] public float parkSpeedThreshold = 0.2f;

        [Tooltip("A hit that pushes the car faster than this (m/s) releases park mode.")]
        [Min(0f)] public float parkReleaseSpeed = 1.5f;

    }
}
