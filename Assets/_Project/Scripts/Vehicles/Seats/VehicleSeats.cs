using UnityEngine;
using System;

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

        public event Action OccupantEntered;
        public event Action OccupantExited;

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
            OccupantEntered?.Invoke();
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

        // Releases the occupant and reports a successful exit.
        public void Exit()
        {
            //---CHECK IF THE VEHICLE HAS SOMEONE INSIDE IT---
            if (!HasOccupant) return;

            //---NO EXIT POINT SET UP: WARN AND STAY IN---
            if (CurrentSeat.ExitPoint == null)
            {
                Debug.LogWarning($"{name}: seat '{CurrentSeat.name}' has no exit point.", this);
                return;
            }

            //---GATHER WHAT WE NEED BEFORE CLEARING---
            Transform exitpoint = CurrentSeat.ExitPoint;
            IVehicleOccupant occupant = Occupant;
            Quaternion exitRotation = Quaternion.Euler(0f, exitpoint.transform.rotation.eulerAngles.y, 0f);

            //---CLEAR THE RECORDS---
            CurrentSeat.SetOccupant(null);
            CurrentSeat = null;
            Occupant = null;
            UpdateDriverInput();

            //---TELL THE OCCUPANT WHERE TO STAND---
            occupant.OnExitVehicle(exitpoint.position, exitRotation);
            OccupantExited?.Invoke();

        }

        public void SwitchSeats()
        {
            //---NOBODY INSIDE, NOTHING TO SWITCH---
            if (!HasOccupant) return;

            int currentSeatIndex = -1;

            //---FINDING THE CURRENT SEATS INDEX---
            for(int i = 0; i < vehicleSeats.Length; i++)
            {
                if (vehicleSeats[i] == CurrentSeat) currentSeatIndex = i; 
            }

            //---CHECKING THE OTHER SEATS IN ORDER, WRAPPING BACK TO 0---
            for (int step = 1; step < vehicleSeats.Length; step++)
            {
                int candidateIndex = (currentSeatIndex + step) % vehicleSeats.Length;
                VehicleSeat candidate = vehicleSeats[candidateIndex];

                //---SKIPPING IF THE SEAT IS NULL OR OCCUPIED---
                if(!candidate || !candidate.IsFree) continue;

                //---LEAVE THE OLD SEAT ONLY NOW THAT A FREE ONE IS FOUND---
                CurrentSeat.SetOccupant(null);

                SitIn(candidate);

                return;
            }

            //---NO FREE SEAT FOUND: STAY IN THE CURRENT ONE---

        }
    }
}

