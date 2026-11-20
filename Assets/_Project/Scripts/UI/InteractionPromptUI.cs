using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private TMP_Text promptText;

    private void OnEnable()
    {
        if (interactor == null || promptText == null)
        {
            return;
        }

        interactor.PromptChanged += UpdatePrompt;
        UpdatePrompt(interactor.CurrentPrompt);
    }

    private void OnDisable()
    {
        if (interactor != null)
        {
            interactor.PromptChanged -= UpdatePrompt;
        }

        if (promptText != null)
        {
            promptText.text = "";
        }
    }

    private void UpdatePrompt(string prompt)
    {
        promptText.text = prompt;
    }
}