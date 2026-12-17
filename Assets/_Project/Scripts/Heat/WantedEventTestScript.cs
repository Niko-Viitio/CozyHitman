using UnityEngine;

public class WantedEventTestScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WantedStateManager.Instance.OnWantedStateChange.AddListener(WantedEventFiredCheck);
    }

    // Update is called once per frame
    void Update()
    {
        WantedStateManager.Instance.WantedTimer();
        
    }
    void WantedEventFiredCheck(bool isWanted)
    {
        Debug.Log("WANTED STATE CHANGED" + isWanted);
    }
}
