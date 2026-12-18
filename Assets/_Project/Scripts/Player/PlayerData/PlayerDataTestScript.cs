using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDataTestScript : MonoBehaviour
{
    [SerializeField] SO_PlayerData playerData;
    [SerializeField] TextMeshProUGUI moneyText;
    public void Add10Money()
    {
        playerData.AddMoney(10);
        moneyText.text = playerData.PlayerMoney.ToString();
    }
    public void Add50Money()
    {
        playerData.AddMoney(50);
        moneyText.text = playerData.PlayerMoney.ToString();
    }
    public void Add100Money()
    {
        playerData.AddMoney(100);
        moneyText.text = playerData.PlayerMoney.ToString();
    }
    public void Reduce10Money()
    {
        playerData.ReduceMoney(10);
        moneyText.text = playerData.PlayerMoney.ToString();
    }
    public void Reduce50Money()
    {
        playerData.ReduceMoney(50);
        moneyText.text = playerData.PlayerMoney.ToString();
    }
    public void Reduce100Money()
    {
        playerData.ReduceMoney(100);
        moneyText.text = playerData.PlayerMoney.ToString();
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
}
