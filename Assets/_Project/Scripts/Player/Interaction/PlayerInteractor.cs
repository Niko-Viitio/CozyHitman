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

        Keyboard keyboard = Keyboard.current;

        bool interactionPressed =
            keyboard != null &&
            (target is VehicleInteractable
                ? keyboard.fKey.wasPressedThisFrame
                : keyboard.eKey.wasPressedThisFrame);

        if (target != null && interactionPressed)
        {
            target.Interact(this);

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

    private void OnDisable()
    {
        feedbackUntil = 0f;
        SetPrompt("");
    }

    private int enabledFrame;

    private void OnEnable()
    {
        enabledFrame = Time.frameCount;
    }
}