using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Corkboard : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isInRange = true;
    public string InteractionPrompt => isInRange ? "E - Show Contracts" : "E - Close contracts";
    public void Interact(PlayerInteractor playerInteractor)
    {
        isInRange = !isInRange;
    }
}
