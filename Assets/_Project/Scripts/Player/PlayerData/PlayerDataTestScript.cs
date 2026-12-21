using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDataTestScript : MonoBehaviour
{
    [SerializeField] SO_PlayerData playerData;
    [SerializeField] TextMeshProUGUI moneyText;
    public void Add10Money()
    {
        playerData.TryAddMoney(10);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void Add50Money()
    {
        playerData.TryAddMoney(50);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void Add100Money()
    {
        playerData.TryAddMoney(100);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void AddMegaMoney()
    {
        playerData.TryAddMoney(1000000000);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void Reduce10Money()
    {
        playerData.TryReduceMoney(10);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void Reduce50Money()
    {
        playerData.TryReduceMoney(50);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void Reduce100Money()
    {
        playerData.TryReduceMoney(100);
        moneyText.text = playerData.MoneyEarned.ToString();
    }
    public void AddTargetKilled()
    {
        playerData.AddTargetsKilled();
    }
    public void AddNonTargetKilled()
    {
        playerData.AddNonTargetsKilled();
    }
    public void AddContractsComplete()
    {
        playerData.AddContractsCompleted();
    }
    public void ResetContracts()
    {
        playerData.ResetContractsCompleted();
    }
    public void ResetTargets()
    {
        playerData.ResetTargetsKilled();
    }
    public void ResetNonTargets()
    {
        playerData.ResetNonTargetsKilled();
    }
    public void ResetMoney()
    {
        playerData.ResetMoneyEarned();
    }
}
