## Functionality
UnityEvent\<bool\> OnWantedStateChange can be listened to in other scripts. Invokes when SetWantedState(bool wantedState) is called. is called.

### Breakdown
- WantedStateManager Instance - needs to be added in scene
- SetWantedState(bool wantedState): Takes bool as a parameter. If same as current wanted state -> return. Otherwise change wanted state and if Event OnWantedStateChange is available invoke the event.
- SetWantedTrue() and SetWantedFalse(): Uses SetWantedState(bool wantedState) as the setter function name suggests.
- GetWantedState(): Returns wantedstate as bool.

### Usage
Add WantedStateManager.Instance.OnWantedStateChange.AddListener("FunctionToBeFiredInOtherScript") in a script to react when SetWantedState(bool wantedState) is used elsewhere.