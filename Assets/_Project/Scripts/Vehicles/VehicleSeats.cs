using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// The car's seating manager: puts occupants into free seats
    /// and only lets the car be driven from the driver seat.
    /// </summary>

    [RequireComponent (typeof (VehicleController))]
    public class VehicleSeats : MonoBehaviour
    {
        [Tooltip("Array of the vehicle seat components")]
        [SerializeField] private VehicleSeat[] vehicleSeats;

        [Header("Testing")]
        [Tooltip("While nobody is in the car, drive it anyway. For testing without a player.")]
        [SerializeField] private bool driveWithoutOccupant = true;

        public IVehicleOccupant Occupant { get; private set; }
        public VehicleSeat CurrentSeat { get; private set; }
        public bool HasOccupant => Occupant != null;

        private VehicleController controller;
        private IVehicleInput driverInput;

        private void Awake()
        {
            controller = GetComponent<VehicleController>();
            driverInput = GetComponent<IVehicleInput>();
        }

        private void Start()
        {
            UpdateDriverInput();
        }

        public bool TryEnter(IVehicleOccupant occupant)
        {
            //---NOBODY TO SEAT, OR THE CAR IS ALREADY TAKEN---
            if (occupant == null || HasOccupant) return false;

            //---NO FREE SEAT---
            VehicleSeat seat = FindFreeSeat();
            if (seat == null) return false;

            //---REMEMBER WHO GOT IN, THEN SEAT THEM---
            Occupant = occupant;
            SitIn(seat);
            return true;
        }

        private VehicleSeat FindFreeSeat()
        {
            //---TRY FINDING A DRIVER SEAT FIRST---
            for (int i = 0; i < vehicleSeats.Length; i++)
            {
                if (vehicleSeats[i] && vehicleSeats[i].IsFree && vehicleSeats[i].IsDriver) return vehicleSeats[i];
            }

            //---IF DRIVER SEAT NOT FOUND, THEN ANY FREE SEAT---
            for (int i = 0; i < vehicleSeats.Length; i++)
            {
                if (vehicleSeats[i] && vehicleSeats[i].IsFree) return vehicleSeats[i];
            }

            //---NOT FREE SEATS FOUND---
            return null;
        }

        private void SitIn(VehicleSeat seat)
        {
            CurrentSeat = seat;
            seat.SetOccupant(Occupant);
            Occupant.OnEnterVehicle(seat);

            UpdateDriverInput();    
        }

        private void UpdateDriverInput()
        {
            bool hasDriver = (HasOccupant && CurrentSeat.IsDriver) || (driveWithoutOccupant && !HasOccupant);

            if (hasDriver)
            {
                controller.SetInputSource(driverInput);
            }
            else 
            {
                controller.SetInputSource(null);
            }
        }
    }
}

