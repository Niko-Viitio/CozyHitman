/// <summary>
/// Anything that can drive a car: the player, an AI, a replay.
/// </summary>

namespace Vehicles
{
    public interface IVehicleInput
    {
        /// <summary> -1 = full reverse / brake, 1 = full throttle.</summary>
        float Throttle { get; }

        /// <summary> -1 = full left, 1 = full right.</summary>
        float Steer { get; }

        /// <summary> Stops the car, can be used for drifting</summary>
        bool Handbrake { get; }
    }

}
