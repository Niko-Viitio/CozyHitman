#SO_PlayerData

## Functionality 
SO_PlayerData is a scriptable object that holds data related to player. For now it can be used to add/reduce Money and add/reset Targets killed, contracts completed, non targets killed.

## Breakdown
- SO_PlayerData can be assigned in the inspector to the objects that need to call these functions to change the values of the player data scriptable object.
- For testing purposes, buttons call related functions to change the values.

### Variables
- public int MoneyEarned
- public int ContractsComplete
- public int TargetsKilled
- public int NonTargetsKilled

### Functions
- public bool TryAddMoney(int moneyAmount): adds the moneyAmount to moneyEarned. If value is negative or 0, returns false.
- public bool TryReduceMoney(int moneyAmount): Reduces the moneyAmount from moneyEarned. If player has less than that amount or value reduced is negative or 0, returns false.
- public void AddTargetsKilled(): Adds 1 to targetsKilled.
- public void AddContractsCompleted(): Adds 1 to contractsComplete.
- public void AddNonTargetsKilled(): Adds 1 to nonTargetsKilled.
- public void ResetTargetsKilled(): Resets targetsKilled to 0.
- public void ResetContractsCompleted(): Resets contractsComplete to 0.
- public void ResetNonTargetsKilled(): Resets nonTargetsKilled to 0.
- public void ResetMoneyEarned(): Resets moneyEarned to 0.
## Testing
- In Sandbox_Valtteri play scene and open the TestPlayerData scriptable object in the inspector (_Project -> Data -> PlayerData -> TestPlayerData)
- Press the buttons in the PLAYERDATA UI canvas. Buttons should react accordingly to what they say.
- The money should change on the UI as well as in the inspector.
- "Pay X" buttons should print a message in console if player doesn't have enough money and the money should remain as is.
- "TargetsKilled", "NonTargetsKilled", "ContractsComplete" buttons should add 1 in the inspector. "Reset X" should reset them to 0.

### Notes
- More functionality can be added later on if needed. For example if inventory wants to be stored inside, old contracts should be stored somewhere etc..
- This scriptable object could be used for player stats to show in end screen of a mission or some other record of completed progress.

### Owner
Valtteri Korhonen / jelmiz1
