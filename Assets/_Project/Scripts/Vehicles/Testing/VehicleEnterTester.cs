using UnityEngine;
using UnityEngine.InputSystem;

namespace Vehicles
{
    /// <summary>
    /// A tester for entering and exiting logic
    /// Just for testing! Will be replaced by interaction system
    /// </summary>

    [RequireComponent(typeof(PlayerVehicleOccupant))]
    public class VehicleEnterTester : MonoBehaviour
    {
        [Tooltip("VehicleSeats that is used with entering and exiting but also as vehicle transform")]
        [SerializeField] private VehicleSeats seats;
        [Tooltip("Distance between player and vehicle where you can enter the vehicle")]
        [SerializeField] private float enterDistance = 4f;

        private PlayerVehicleOccupant occupant;

        private void Awake()
        {
            occupant = GetComponent<PlayerVehicleOccupant>();

            if (seats == null)
                Debug.LogWarning("Seats script not referenced in the vehicle tester!");
        }

        private void Update()
        {
            if (seats == null) return;
        
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;   

            float distance = Vector3.Distance(occupant.transform.position, seats.transform.position);

            if (distance < enterDistance && !occupant.IsSeated && keyboard.fKey.wasPressedThisFrame)
            {
                seats.TryEnter(occupant);
            }
            else if(occupant.IsSeated && keyboard.fKey.wasPressedThisFrame)
            {
                seats.Exit();
            }

        }
    }

}
