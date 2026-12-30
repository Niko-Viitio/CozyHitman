using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Corkboard : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isInRange = false;
    [SerializeField] private GameObject ContractUI;
    //Add components that need to be disabled when contract selection is open. TimeScale = 0, Input to UI and disable movement, Camera to show contract etc...
    public string InteractionPrompt => isInRange ? "E - Show Contracts" : "E - Close contracts";
    public void Awake()
    {
        
    }
    public void Interact(PlayerInteractor playerInteractor)
    {
        if (isInRange) 
        {
            ContractUI.SetActive(true);
        }
        else
        {
            ContractUI.SetActive(false);
        }
        isInRange = !isInRange;
    }
}
