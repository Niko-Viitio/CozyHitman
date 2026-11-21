Markdown editors are recommended for reading this. Try Obsidian, for example.

## Preparation
To use NPC Framework, what you need the most is `NPC.NPCManager`. Using it, you can create, remove and get the whole list of all NPCs.

Make sure that the scene has a GameObject with an `NPC.NPCManager` script component on it and with filled out serialized fields. To avoid doing this every time, you can use NPCManager prefab, it should be somewhere in the files.

## Interact with NPCs
Everytime you need to evoke some sort of an effect on one specific NPC, you can retrieve `NPC.NonPlayableCharacter` using `GetComponent<>` on a target `GameObject`. IF you need to get all NPCs, use `NPC.NPCManager.GetAllInstances()` to get `List<NonPlayableCharacter>` of all currently active NPCs. You can also use `GetAllInstanceGameObjects()` to directly get `List<GameObject>` of all currently active NPCs.

For example, if you want to cause mass panic from a gun shot, within your weapon script call `NPC.NPCManager.GetAllInstances()` and use `Scare` on every element of a returned `List<NonPlayableCharacter>`.

See `Reference.md` for more information on classes and methods they use.

## Why is it `NPC.*`?
Because NPC framework scripts are made within `NPC` namespace; this is done for proper separation of classes of different frameworks within this project.

If you pass `using NPC` at the start of your script, you won't be needing to write `NPC.` every time.