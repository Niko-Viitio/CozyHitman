using UnityEngine;

public class InteractableDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 90f;
    [SerializeField, Min(1f)] private float rotationSpeed = 180f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen;

    public string InteractionPrompt =>
        isOpen ? "E — Close door" : "E — Open door";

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

    private void Update()
    {
        Quaternion targetRotation =
            isOpen ? openRotation : closedRotation;

        hinge.localRotation = Quaternion.RotateTowards(
            hinge.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    public void Interact(PlayerInteractor interactor)
    {
        isOpen = !isOpen;
    }
}