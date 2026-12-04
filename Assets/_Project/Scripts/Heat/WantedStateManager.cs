using UnityEngine;
using UnityEngine.Events;
public class WantedStateManager : MonoBehaviour
{
    public static WantedStateManager Instance;
    public UnityEvent<bool> OnWantedStateChange = new UnityEvent<bool>(); // The event that should be used when wanting to listen to change of wanted state
    private bool isWanted;
    void Awake()
    {
        //Create a new instance and destroy duplicate if one already exists.
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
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
   
    //Set and Get - Setters mainly to use for buttons
    public void SetWantedTrue()
    {
        SetWantedState(true);
    }
    public void SetWantedFalse()
    {
        SetWantedState(false);
    }
    public bool GetWantedState()
    {
        return isWanted;
    }
}
