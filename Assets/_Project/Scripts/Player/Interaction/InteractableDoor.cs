using System;
using UnityEngine;

public class InteractableDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 90f;
    [SerializeField, Min(1f)] private float rotationSpeed = 180f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen;
    private bool isMoving;

    public event Action OpeningStarted;
    public event Action Closed;

    public string InteractionPrompt =>
        isOpen ? "E — Close door" : "E — Open door";

    // Records the closed and open hinge rotations.
    private void Awake()
    {
        if (hinge == null)
        {
            hinge = transform;
        }

        closedRotation = hinge.localRotation;
        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);
    }

    // Rotates the door and reports completed closing.
    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        Quaternion targetRotation =
            isOpen ? openRotation : closedRotation;

        hinge.localRotation = Quaternion.RotateTowards(
            hinge.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(hinge.localRotation, targetRotation) > 0.01f)
        {
            return;
        }

        hinge.localRotation = targetRotation;
        isMoving = false;

        if (!isOpen)
        {
            Closed?.Invoke();
        }
    }

    // Changes the target state and reports opening.
    public void Interact(PlayerInteractor interactor)
    {
        isOpen = !isOpen;
        isMoving = true;

        if (isOpen)
        {
            OpeningStarted?.Invoke();
        }
    }
}