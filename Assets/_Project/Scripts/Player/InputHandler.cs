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
    private InputAction attackAction;
    private InputAction reloadAction;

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
    public event Action<bool> AttackStateChanged;
    public event Action ReloadRequested;

    private void Awake()
    {
        //set declared actions from inputSystem
        moveAction = InputSystem.actions.FindAction("Player/Move");
        sprintAction = InputSystem.actions.FindAction("Player/Sprint");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        crouchAction = InputSystem.actions.FindAction("Player/Crouch");
        attackAction = InputSystem.actions.FindAction("Player/Attack");
        reloadAction = InputSystem.actions.FindAction("Player/Reload");
    }

    private void OnEnable()
    {
        //subscribe to actions on script run
        moveAction.Enable();
        sprintAction.Enable();
        jumpAction.Enable();
        crouchAction.Enable();
        attackAction.Enable();
        reloadAction.Enable();

        jumpAction.performed += OnJumpPerformed;
        attackAction.started += OnAttackStarted;
        attackAction.canceled += OnAttackStopped;
        reloadAction.performed += OnReloadPerformed;
    }

    private void OnDisable()
    {
        //unsubscribe from actions on script stop
        jumpAction.performed -= OnJumpPerformed;
        attackAction.started -= OnAttackStarted;
        attackAction.canceled -= OnAttackStopped;
        reloadAction.performed -= OnReloadPerformed;

        moveAction.Disable();
        sprintAction.Disable();
        jumpAction.Disable();
        crouchAction.Disable();
        attackAction.Disable();
        reloadAction.Disable();
    }


    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        JumpRequested?.Invoke();
    }

    private void OnAttackStarted(InputAction.CallbackContext context) => AttackStateChanged?.Invoke(true);
    private void OnAttackStopped(InputAction.CallbackContext context) => AttackStateChanged?.Invoke(false);

    private void OnReloadPerformed(InputAction.CallbackContext context)
    {
        ReloadRequested?.Invoke();
    }
}
