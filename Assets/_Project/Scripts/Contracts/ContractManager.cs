using UnityEngine;

public enum ContractState { None, Started, InProgress, Done, Failed };
public class ContractManager : MonoBehaviour
{
    //Contract states not started / in progress / done / failed
    //Started - When interacting and pretting "CHOOSE" or something. State changes to started. Started might be in hideout before going out. After going out and doing the contract change state into "in progress". If changing contract in hideout, different contract will be started. "If contract state = started voi vaan progress tohon in progress.
    //Done, when target has been eliminated and escape is successful. Track stats, was player noticed, which method was use in elimination etc. affects the bonus.
    //Failed. If target escapes or player is caught state changes to failed.
    public ContractState state = ContractState.None;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void ContractStateMachine (ContractState newState)
    {
        //Check if somehow tries to change to same state
        if (newState == state) return;

        switch (newState)
        {
            case ContractState.None: /*Change state to none and do something*/ break;

            case ContractState.Started: /*Function for started contract*/ break;

            case ContractState.InProgress: /*Function for in progress*/ break;

            case ContractState.Done: /*Function for done*/ break;

            case ContractState.Failed:/*Function for fail*/ break;
        }
    }
}
