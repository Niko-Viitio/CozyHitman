using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;
    private InputAction crouchAction;
    private InputAction attackAction;
    private InputAction reloadAction;
    private InputAction toggleWeaponAction;

    public Vector2 Move => moveAction.ReadValue<Vector2>();
    public bool IsSprinting => sprintAction.IsPressed();
    public bool IsCrouching => crouchAction.IsPressed();

    public Vector2 MouseDelta =>
        Mouse.current == null
            ? Vector2.zero
            : Mouse.current.delta.ReadValue();

    public event Action JumpRequested;
    public event Action<bool> AttackStateChanged;
    public event Action ReloadRequested;
    public event Action ToggleWeaponRequested;

    // Finds the project-wide actions used by the player.
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move", true);
        sprintAction = InputSystem.actions.FindAction("Player/Sprint", true);
        jumpAction = InputSystem.actions.FindAction("Player/Jump", true);
        crouchAction = InputSystem.actions.FindAction("Player/Crouch", true);
        attackAction = InputSystem.actions.FindAction("Player/Attack", true);
        reloadAction = InputSystem.actions.FindAction("Player/Reload", true);
        toggleWeaponAction =
            InputSystem.actions.FindAction("Player/ToggleWeapon", true);
    }

    // Subscribes to input callbacks and enables player actions.
    private void OnEnable()
    {
        jumpAction.performed += OnJumpPerformed;
        attackAction.started += OnAttackStarted;
        attackAction.canceled += OnAttackStopped;
        reloadAction.performed += OnReloadPerformed;
        toggleWeaponAction.performed += OnToggleWeaponPerformed;

        moveAction.Enable();
        sprintAction.Enable();
        jumpAction.Enable();
        crouchAction.Enable();
        attackAction.Enable();
        reloadAction.Enable();
        toggleWeaponAction.Enable();
    }

    // Removes input callbacks and disables player actions.
    private void OnDisable()
    {
        jumpAction.performed -= OnJumpPerformed;
        attackAction.started -= OnAttackStarted;
        attackAction.canceled -= OnAttackStopped;
        reloadAction.performed -= OnReloadPerformed;
        toggleWeaponAction.performed -= OnToggleWeaponPerformed;

        moveAction.Disable();
        sprintAction.Disable();
        jumpAction.Disable();
        crouchAction.Disable();
        attackAction.Disable();
        reloadAction.Disable();
        toggleWeaponAction.Disable();

        AttackStateChanged?.Invoke(false);
    }

    // Forwards a jump request to the player controller.
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        JumpRequested?.Invoke();
    }

    // Starts attacking while gameplay is running.
    private void OnAttackStarted(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f)
            return;

        AttackStateChanged?.Invoke(true);
    }

    // Clears the attack state even when gameplay is paused.
    private void OnAttackStopped(InputAction.CallbackContext context)
    {
        AttackStateChanged?.Invoke(false);
    }

    // Forwards a reload request while gameplay is running.
    private void OnReloadPerformed(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f)
            return;

        ReloadRequested?.Invoke();
    }

    // Requests one weapon visibility toggle per press.
    private void OnToggleWeaponPerformed(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f)
            return;

        ToggleWeaponRequested?.Invoke();
    }
}