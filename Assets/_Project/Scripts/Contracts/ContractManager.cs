using UnityEngine;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
public enum ContractState { None, Started, InProgress, Done, Failed };
public class ContractManager : MonoBehaviour
{
    //Contract states not started / in progress / done / failed
    //Started - When interacting and pretting "CHOOSE" or something. State changes to started. Started might be in hideout before going out. After going out and doing the contract change state into "in progress". If changing contract in hideout, different contract will be started. "If contract state = started voi vaan progress tohon in progress.
    //Done, when target has been eliminated and escape is successful. Track stats, was player noticed, which method was use in elimination etc. affects the bonus.
    //Failed. If target escapes or player is caught state changes to failed.

    //List to store new created Scriptable Object Contracts. Is used for selecting contracts.
    public List<ContractData> availableContracts;
    public int contractIndex = 0;
    public ContractState state;
    public event System.Action<ContractState> StateChanged;

    [Header("UI ELEMENTS FOR TESTING")]
    public TextMeshProUGUI contractStateText;
    public TextMeshProUGUI targetName;
    public TextMeshProUGUI targetTraits;
    public TextMeshProUGUI targetHint;
    public TextMeshProUGUI feeText;
    public TextMeshProUGUI bonusText;

    void Start()
    {
        if (availableContracts == null ||
        contractIndex < 0 ||
        contractIndex >= availableContracts.Count)
            {
                return;
            }

        //Just to show something at the start
        ShowContractData(availableContracts[contractIndex]);
    }

    // Updates contract state and notifies listeners when it changes.
    void SwitchContractState (ContractState newState)
    {
        //Check if somehow tries to change to same state
        if (newState == state) return;

        //Updates also the variable that holds state
        state = newState;
        StateChanged?.Invoke(state);

        if (contractStateText == null)
        {
            return;
        }

        switch (newState)
        {
            case ContractState.None: contractStateText.text = "NONE"; break;

            case ContractState.Started: contractStateText.text = "STARTED"; break;

            case ContractState.InProgress: contractStateText.text = "IN PROGRESS"; break;

            case ContractState.Done: contractStateText.text = "DONE"; break;

            case ContractState.Failed: contractStateText.text = "FAILED"; break;
        }
    }
    //FIRST TIME CHECK SET THE DEFAULT TO LIST 0 INDEX!
    void ShowContractData(ContractData targetInfoData)
    {
        if (targetInfoData == null ||
        targetName == null ||
        targetTraits == null ||
        targetHint == null ||
        feeText == null ||
        bonusText == null)
            {
                return;
            }

        targetName.text = "Name: " + targetInfoData.name;
        targetTraits.text = "Traits: ";
        for(int i= 0; i <= targetInfoData.traits.Count - 1; i++)
        {
            targetTraits.text += targetInfoData.traits[i].traitName + " ";
          
        }
        targetHint.text = "Hints: " + targetInfoData.hintText;
        feeText.text = "Fee: " + targetInfoData.baseFee.ToString();
        bonusText.text = "Bonus: " + targetInfoData.bonus.ToString();
    }
    //THESE FUNCTIONS ARE FOR TESTING THE LIST. USED FOR BUTTON EVENT TO BROWSE CONTRACTS
    public void NextContract()
    {
        contractIndex++;
        if (availableContracts.Count == 0) return;
 
        else if (contractIndex + 1 > availableContracts.Count)
        {
            contractIndex = 0;
            ShowContractData(availableContracts[contractIndex]);
        }
        else
        {
            ShowContractData(availableContracts[contractIndex]);
        }
        
    }
    public void PreviousContract()
    {
        contractIndex--;
        if (availableContracts.Count == 0) return;

        else if (contractIndex < 0)
        {
            contractIndex = availableContracts.Count-1;
            ShowContractData(availableContracts[contractIndex]);
        }
        else
        {
            ShowContractData(availableContracts[contractIndex]);
        }
    }
    //CONTRACT STATE SETTER FUNCTIONS
    public void SetContractStateSelected()
    {
        SwitchContractState(ContractState.Started);
    }
    public void SetContractStateDone()
    {
        SwitchContractState(ContractState.Done);
    }
    public void SetContractStateFailed()
    {
        SwitchContractState(ContractState.Failed);
    }
    public void SetContractStateInProgress()
    {
        SwitchContractState(ContractState.InProgress);
    }
    public void SetContractStateNone()
    {
        SwitchContractState(ContractState.None);
    }
    //Getter
    public ContractState GetCurrentContractState()
    {
        return state;
    }

}
