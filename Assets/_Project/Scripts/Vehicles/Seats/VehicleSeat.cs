using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// One seat in a vehicle. Place it at eye level, facing forward.
    /// Remembers who is sitting in it.
    /// </summary>

    public class VehicleSeat : MonoBehaviour
    {
        [Tooltip("Where the occupant stands after getting out. Empty = next to the seat.")]
        [SerializeField] private Transform exitPoint;

        [Tooltip("Tick for the driver seat: whoever sits here controls the car.")]
        [SerializeField] private bool isDriver;

        public Transform ExitPoint => exitPoint;
        public bool IsDriver => isDriver;
        public IVehicleOccupant Occupant { get; private set; }

        public bool IsFree => Occupant == null;

        public void SetOccupant(IVehicleOccupant occupant)
        {
            Occupant = occupant;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = IsDriver ? Color.green : Color.yellow;

            Gizmos.DrawWireSphere(transform.position, 0.12f);
            Gizmos.DrawRay(transform.position, transform.forward * 0.5f);

            if (exitPoint != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(transform.position, exitPoint.position);
                Gizmos.DrawWireSphere(exitPoint.position, 0.25f);
            }
        }

    }

}

