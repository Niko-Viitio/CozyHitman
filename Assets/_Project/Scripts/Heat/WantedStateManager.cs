using UnityEngine;
using UnityEngine.Events;
public class WantedStateManager : MonoSingleton<WantedStateManager>
{
    public UnityEvent<bool> OnWantedStateChange = new UnityEvent<bool>(); // The event that should be used when wanting to listen to change of wanted state
    private bool isWanted;
    [SerializeField] private float wantedTime = 5f;
   
    //To use in other scripts WantedStateManager.Instance.OnWantedStateChange.AddListener(FunctionToBeFiredInOtherScript);
    public void SetWantedState(bool wantedState)
    {
        if(wantedState == isWanted)
        {
            return;
        }
        isWanted = wantedState;
        
        if(OnWantedStateChange != null)
        {
            OnWantedStateChange.Invoke(isWanted);
        }
    }
    public void WantedTimer()
    {
        if (isWanted) //&& Not seen at the moment
        {
            wantedTime = wantedTime - 1 * Time.deltaTime;
            
               
                if (wantedTime <= 0)
                {
                    SetWantedFalse();
                }
            
        }
    }
    //Set and Get - Setters mainly to use for buttons
    public void SetWantedTrue()
    {
        SetWantedState(true);
        WantedTimer(); 
    }
    public void SetWantedFalse()
    {
        SetWantedState(false);
        SetWantedTimer(5);
       
    }
    public void SetWantedTimer(float time)
    {
        wantedTime = time;
    }
    public bool GetWantedState()
    {
        return isWanted;
    }
}
