using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private InputAction moveAction, sprintAction, jumpAction, crouchAction;

    public Vector2 Move => moveAction.ReadValue<Vector2>();

    //lambda functions to check if InputSystem sprint or crouch keys are pressed
    public bool IsSprinting => sprintAction.IsPressed();
    public bool IsCrouching => crouchAction.IsPressed();

    //get mouse position
    public Vector2 MouseDelta
    {
        get
        {
            return Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue();
        }
    }

    public event Action JumpRequested;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        jumpAction = InputSystem.actions.FindAction("Jump");
        crouchAction = InputSystem.actions.FindAction("Crouch");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        sprintAction.Enable();
        jumpAction.Enable();
        crouchAction.Enable();

        jumpAction.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJumpPerformed;

        moveAction.Disable();
        sprintAction.Disable();
        jumpAction.Disable();
        crouchAction.Disable();
    }


    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        JumpRequested?.Invoke();
    }

    private void Update()
    {   
    }
}
