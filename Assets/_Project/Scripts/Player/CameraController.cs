using UnityEngine;

[RequireComponent(typeof(InputHandler))]

public class CameraController : MonoBehaviour
{
    private Camera playerCamera;
    private InputHandler inputHandler;
    private Transform playerTransform;
    private CharacterController characterController;


    //sets camera sensitivity and camera angle limits
    [Header("View settings")]
    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90.0f;
    [Header("Crouch camera")]
    [SerializeField] private float crouchCameraOffset = -0.5f;
    [SerializeField] private float cameraTransitionTime = 0.15f;
    private float lookAngle;
    private float standingHeight;
    private Vector3 standingLocalPosition;
    private Vector3 cameraTransitionVelocity;

    private void Awake()
    {
        inputHandler = GetComponentInParent<InputHandler>();
        characterController = GetComponentInParent<CharacterController>();

        playerTransform = characterController.transform;
        playerCamera = GetComponentInChildren<Camera>();

        standingHeight = characterController.height;
        standingLocalPosition = transform.localPosition;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void HandleLooking(Vector2 mouseDelta)
    {
        //takes mouseDelta from InputHandler, and moves camera. Clamps camera Y-axis to -/+LookAngleLimit
        lookAngle += -mouseDelta.y * LookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle, -LookAngleLimit, LookAngleLimit);

        transform.localRotation = Quaternion.Euler(lookAngle, 0f, 0f);
        //rotate player left/right
        playerTransform.Rotate(Vector3.up,mouseDelta.x * LookSensitivity);
    }
    private void UpdateCrouchCamera()
    {
        //changes camera height based on crouch or not 
        float cameraOffset = 0f;
        if (characterController.height < standingHeight)
        {
            cameraOffset = crouchCameraOffset;
        }

        Vector3 targetPosition = standingLocalPosition;
        targetPosition.y += cameraOffset;

        transform.localPosition = Vector3.SmoothDamp(
            transform.localPosition,
            targetPosition,
            ref cameraTransitionVelocity,
            cameraTransitionTime);
    }

    void LateUpdate()
    {
        HandleLooking(inputHandler.MouseDelta);
        UpdateCrouchCamera();
    }
}
