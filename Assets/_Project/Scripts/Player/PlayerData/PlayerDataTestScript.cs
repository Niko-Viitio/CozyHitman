using UnityEngine;

public class PlayerDataTestScript : MonoBehaviour
{
    [SerializeField] SO_PlayerData playerData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Add10Money()
    {
        playerData.AddMoney(10);
    }
    public void Add50Money()
    {
        playerData.AddMoney(50);
    }
    public void Add100Money()
    {
        playerData.AddMoney(100);
    }
    public void Reduce10Money()
    {
        playerData.ReduceMoney(10);
    }
    public void Reduce50Money()
    {
        playerData.ReduceMoney(50);
    }
    public void Reduce100Money()
    {
        playerData.ReduceMoney(100);
    }
}
