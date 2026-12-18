using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_PlayerData", menuName = "Scriptable Objects/SO_PlayerData")]
public class SO_PlayerData : ScriptableObject
{
    //This SO holds data related to player. Could be used for Save system to store data and used in other scripts as player data handler.

    [Header("Player Inventory/Equipment")]
    [SerializeField] private int playerMoney; 

    [Header("Player mission stats")]
    [SerializeField] private int contractsComplete;
    
    [SerializeField] private int targetsKilled;

    //If wanting to track how many innocent killed
    [SerializeField] private int nonTargetsKilled;


  
    //Functions to change the values of the scriptable object 
    public int PlayerMoney => playerMoney;
    
    public int ContractsComplete => contractsComplete;
    public int TargetsKilled => targetsKilled;
    public int NonTargetsKilled => nonTargetsKilled;

    //Functions to change variable values. Should be called in other scripts.
    public void AddMoney(int moneyAmount) => playerMoney += moneyAmount;
    public void ReduceMoney(int moneyAmount)
    {
        if(moneyAmount > playerMoney)
        {
            Debug.Log("Player doesn't have enough money!");
        } else
        {
            playerMoney -= moneyAmount;
        }
    }
    public void AddTargetsKilled() => targetsKilled++;
    public void AddContractsCompleted() => contractsComplete++;
    public void AddNonTargetsKilled() => nonTargetsKilled++;
    public void ResetTargetsKilled() => targetsKilled = 0;
    public void ResetContractsCompleted() => contractsComplete = 0;
    public void ResetNonTargetsKilled() => nonTargetsKilled = 0;
      

}

