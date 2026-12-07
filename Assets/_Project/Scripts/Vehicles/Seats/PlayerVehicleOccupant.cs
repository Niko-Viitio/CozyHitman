using UnityEngine;

namespace Vehicles
{
    /// <summary>
    /// Goes on player to enter and exit vehicles
    /// Uses IVehicleOccupant interface that can be also used for NPCs
    /// </summary>

    [RequireComponent(typeof(CharacterController))]
    public class PlayerVehicleOccupant : MonoBehaviour, IVehicleOccupant
    {
        [Tooltip("All the needed components are disabled while seated")]
        [SerializeField] private Behaviour[] disabledWhileSeated;

        [Tooltip("The player's camera (eyes). Drag the camera child object here.")]
        [SerializeField] private Transform view;

        private CharacterController characterController;
        private Transform originalParent;

        public bool IsSeated { get; private set; }  

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (view == null)
                Debug.LogError($"{name}: View (the player's camera) is not assigned.", this);
        }

        public void OnEnterVehicle(VehicleSeat seat)
        {
            //---FIRST TIME GETTING IN: REMEMBER WHERE THE PLAYER BELONGS, STOP WALKING---
            if (!IsSeated)
            {
                originalParent = transform.parent;
                SetWalking(false);
            }

            //---ATTACH TO THE SEAT AND FACE FORWARD---
            transform.SetParent(seat.transform, true);
            transform.rotation = seat.transform.rotation;

            //---MOVE THE WHOLE PLAYER SO THE CAMERA LANDS EXACTLY ON THE SEAT POINT---
            transform.position += seat.transform.position - view.position;
            
            IsSeated = true;
        }

        public void OnExitVehicle(Vector3 exitPosition, Quaternion exitRotation)
        {
            transform.SetParent(originalParent, true);

            transform.position = exitPosition;
            transform.rotation = exitRotation;

            SetWalking(true);
            IsSeated = false;
        }

        private void SetWalking(bool walking)
        {
            characterController.enabled = walking;

            foreach (Behaviour behaviour in disabledWhileSeated)
            {
                if (behaviour == null) continue;
                behaviour.enabled = walking;
            }
        }

    }

}
