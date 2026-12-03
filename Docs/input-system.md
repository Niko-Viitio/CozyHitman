# Input System

All input goes through the shared Input Actions asset:
`Assets/InputSystem_Actions.inputactions`

## Maps

Each context has its own action map, e.g. `Player` (on foot), `Vehicle` and `UI`.
Only the maps for the current context should be enabled, since contexts can share keys.

## Reading input in code

Use the map-qualified name:

```csharp
InputAction jump = InputSystem.actions.FindAction("Player/Jump");
```

## Editing the asset

The asset is one shared file and merge conflicts in it are hard to fix.

1. Announce in the team chat before editing.
2. Pull `develop` first, keep the PR small, and merge it quickly.
3. Only edit your own map.
4. Keep action names unique across all maps.
5. Keep "Generate C# Class" off.
6. Say in the chat when your PR is merged and the file is free.
