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
    public void Add10XP()
    {
        playerData.AddXP(10);
    }
    public void Add50XP()
    {
        playerData.AddXP(50);
    }
    public void Add100XP()
    {
        playerData.AddXP(100);
    }
}
