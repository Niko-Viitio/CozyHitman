using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// Goes on anything that can sit in a vehicle seat, e.g. the player.
    /// The vehicle only talks to this, never to the occupant's own scripts.
    /// </summary>

    public interface IVehicleOccupant
    {
        /// <summary>
        /// Called when the occupant is placed in a seat, also when switching seats.
        /// </summary>
        void OnEnterVehicle(VehicleSeat seat);

        /// <summary>
        /// Called when the occupant leaves the vehicle.
        /// Stand at exitPosition, facing exitRotation.
        /// </summary>
        void OnExitVehicle(Vector3 exitPosition, Quaternion exitRotation);
    }
}

