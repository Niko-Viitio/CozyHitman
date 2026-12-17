using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_PlayerData", menuName = "Scriptable Objects/SO_PlayerData")]
public class SO_PlayerData : ScriptableObject
{
    //This SO holds all data related to player. Could be used for Save system to store data and used in other scripts as a data storage. Also useful for UI updating if needed.

    [Header("Player Stats")]
    [SerializeField] private int playerMaxHealth;
    [SerializeField] private float playerMaxStamina;
    private float playerCurrentHealth;
    private float playerCurrentStamina;
    [Header("Player Inventory/Equipment")]
    [SerializeField] private int playerMoney;
    //Inventory items currently on player?
    
    [Header("Player Level")]
    [SerializeField] private float playerXP;
    [SerializeField] private int playerLevel;

    [Header("Player contract stats")]
    [SerializeField] private int contractsComplete;
    //Maybe a list of completed contracts? 
    //[SerializeField] private ContractData[] completedContracts;
    [SerializeField] private int targetsKilled;

    //If wanting to track how many innocent killed
    //[SerializeField] private int nonTargetsKilled;
    [Header("Player States")]
    //Wanted?
    [SerializeField] private bool isWanted;
    //Dead?
    [SerializeField] private bool isDead;
    //Contract Active?
    //Seen?
    //What else?

    public int PlayerMaxHealth => playerMaxHealth;
    public float PlayerMaxStamina => playerMaxStamina;
    public float PlayerCurrentHealth => playerCurrentHealth;
    public float PlayerCurrentStamina => playerCurrentStamina;
    public int PlayerMoney => playerMoney;
    public float PlayerXP => playerXP;
    public int PlayerLevel => playerLevel;
    public int ContractsComplete => contractsComplete;
    public int TargetsKilled => targetsKilled;
    public bool IsDead => isDead;
    public bool IsWanted => isWanted;

    //Functions to change variable values. Should be called in other scripts.
    
    public void AddMaxHealth(int hpUpgrade) => playerMaxHealth += hpUpgrade;
    public void AddMaxStamina(int staminaUpgrade) => playerMaxStamina += staminaUpgrade;
    public void AddXP(int xpAmount) => playerXP += xpAmount;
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
    
}

