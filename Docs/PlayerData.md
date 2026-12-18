#SO_PlayerData

## Functionality 
SO_PlayerData is a scriptable object that holds data related to player. For now it can be used to add/reduce Money and add/reset Targets killed, contracts completed, non targets killed.

## Breakdown
- SO_PlayerData can be assigned in the inspector to the objects that need to call these functions to change the values of the player data scriptable object.
- For testing purposes, buttons call related functions to change the values.

### Variables
- public int PlayerMoney
- public int ContractsComplete
- public int TargetsKilled
- public int NonTargetsKilled

### Functions
- public void AddMoney(int moneyAmount): adds the moneyAmount to player money.
- public void ReduceMoney(int moneyAmount): Reduces the moneyAmount from player money. If player has less than that amount, prints Debug message (not enough money).
- public void AddTargetsKilled(): Adds 1 to targetsKilled.
- public void AddContractsCompleted(): Adds 1 to contractsComplete.
- public void AddNonTargetsKilled(): Adds 1 to nonTargetsKilled.
- public void ResetTargetsKilled(): Resets targetsKilled to 0.
- public void ResetContractsCompleted(): Resets contractsComplete to 0.
- public void ResetNonTargetsKilled(): Resets nonTargetsKilled to 0.

## Testing
- In Sandbox_Valtteri play scene and open the TestPlayerData scriptable object in the inspector (_Project -> Data -> PlayerData -> TestPlayerData)
- Press the buttons in the PLAYERDATA UI canvas. Buttons should react accordingly to what they say.
- The money should change on the UI as well as in the inspector.
- "Pay X" buttons should print a message in console if player doesn't have enough money and the money should remain as is.
- "TargetsKilled", "NonTargetsKilled", "ContractsComplete" buttons should add 1 in the inspector. "Reset X" should reset them to 0.

### Notes
- More functionality can be added later on if needed. For example if inventory wants to be stored inside, old contracts should be stored somewhere etc..

### Owner
Valtteri Korhonen / jelmiz1
