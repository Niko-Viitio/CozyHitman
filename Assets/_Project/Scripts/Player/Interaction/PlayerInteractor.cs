using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera interactionCamera;
    [SerializeField, Min(0.1f)] private float interactionRange = 2.5f;
    [SerializeField] private LayerMask interactionMask = ~0;
    [SerializeField] private PlayerInventory inventory;

    public PlayerInventory Inventory => inventory;

    public event Action<string> PromptChanged;

    public string CurrentPrompt { get; private set; } = "";

    private string feedbackMessage = "";
    private float feedbackUntil;

    private InputAction interactAction;
    private InputAction enterVehicleAction;

    private int enabledFrame;


    public event Action ItemPickedUp;
    public event Action ActionUnavailable;

    private void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Player/Interact", true);
        enterVehicleAction = InputSystem.actions.FindAction("Player/EnterVehicle", true);
    }

    public void ShowFeedback(string message, float duration = 2f)
    {
        feedbackMessage = message;
        feedbackUntil = Time.unscaledTime + duration;
        SetPrompt(message);
    }

    private void UpdatePromptForTarget(IInteractable target)
    {
        if (Time.unscaledTime < feedbackUntil)
        {
            SetPrompt(feedbackMessage);
            return;
        }

        SetPrompt(target != null ? target.InteractionPrompt : "");
    }

    private void Update()
    {
        if (Time.frameCount == enabledFrame)
        {
            return;
        }

        if (interactionCamera == null || Time.timeScale == 0f)
        {
            SetPrompt("");
            return;
        }

        IInteractable target = FindTarget();
        UpdatePromptForTarget(target);

        InputAction action = target is VehicleInteractable
            ? enterVehicleAction
            : interactAction;

        bool interactionPressed =
            action.enabled && action.WasPressedThisFrame();

        if (target != null && interactionPressed)
        {
            target.Interact(this);

            if (!isActiveAndEnabled)
            {
                return;
            }

            target = FindTarget();
            UpdatePromptForTarget(target);
        }
    }

    private IInteractable FindTarget()
    {
        Ray ray = interactionCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                interactionRange,
                interactionMask,
                QueryTriggerInteraction.Ignore))
        {
            return null;
        }

        MonoBehaviour[] components =
            hit.collider.GetComponentsInParent<MonoBehaviour>();

        foreach (MonoBehaviour component in components)
        {
            if (component != null &&
                component.isActiveAndEnabled &&
                component is IInteractable interactable)
            {
                return interactable;
            }
        }

        return null;
    }

    private void SetPrompt(string prompt)
    {
        prompt = prompt ?? "";

        if (CurrentPrompt == prompt)
        {
            return;
        }

        CurrentPrompt = prompt;
        PromptChanged?.Invoke(CurrentPrompt);
    }

    // Reports a successful world-item pickup.
    public void NotifyItemPickedUp()
    {
        ItemPickedUp?.Invoke();
    }

    // Reports a rejected interaction and displays its reason.
    public void ReportUnavailable(string message, float duration = 2f)
    {
        ShowFeedback(message, duration);
        ActionUnavailable?.Invoke();
    }

    private void OnDisable()
    {
        interactAction.Disable();
        enterVehicleAction.Disable();

        feedbackUntil = 0f;
        SetPrompt("");
    }

    private void OnEnable()
    {
        enabledFrame = Time.frameCount;

        interactAction.Enable();
        enterVehicleAction.Enable();
    }
}