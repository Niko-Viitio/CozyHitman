using UnityEngine;

namespace Vehicles
{
    public class VehicleWaypoint : MonoBehaviour
    {
        [SerializeField] private float WaypointRadius = 0.5f;



        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(transform.position, WaypointRadius);
        }
    }
}


