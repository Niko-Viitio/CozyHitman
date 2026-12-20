using UnityEngine;
using System;

[RequireComponent(typeof(Renderer))]
public class InteractionTestButton : MonoBehaviour, IInteractable
{
    [SerializeField] private Color activeColor = Color.green;

    private Renderer objectRenderer;
    private MaterialPropertyBlock propertyBlock;
    private bool isActive;
    public event Action Pressed;

    public string InteractionPrompt =>
        isActive ? "E — Turn off" : "E — Turn on";

    // Caches the renderer and its material property block.
    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    // Toggles the button colour and reports a successful press.
    public void Interact(PlayerInteractor interactor)
    {
        isActive = !isActive;

        objectRenderer.GetPropertyBlock(propertyBlock);
        Pressed?.Invoke();

        if (isActive)
        {
            propertyBlock.SetColor("_BaseColor", activeColor);
            propertyBlock.SetColor("_Color", activeColor);
        }
        else
        {
            propertyBlock.Clear();
        }

        objectRenderer.SetPropertyBlock(propertyBlock);

        Debug.Log($"Test button active: {isActive}", this);
    }
}