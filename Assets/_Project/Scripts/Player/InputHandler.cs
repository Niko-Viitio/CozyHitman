using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    //declare used actions from inputSystem
    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;
    private InputAction crouchAction;

    public Vector2 Move => moveAction.ReadValue<Vector2>();

    //lambda functions to check if InputSystem sprint or crouch keys are pressed
    public bool IsSprinting => sprintAction.IsPressed();
    public bool IsCrouching => crouchAction.IsPressed();

    //get mouse movement for camera view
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
        //set declared actions from inputSystem
        moveAction = InputSystem.actions.FindAction("Player/Move");
        sprintAction = InputSystem.actions.FindAction("Player/Sprint");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        crouchAction = InputSystem.actions.FindAction("Player/Crouch");
    }

    private void OnEnable()
    {
        //subscribe to actions on script run
        moveAction.Enable();
        sprintAction.Enable();
        jumpAction.Enable();
        crouchAction.Enable();

        jumpAction.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        //unsubscribe from actions on script stop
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
}
