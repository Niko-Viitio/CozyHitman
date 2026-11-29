The whole NPC Framework is done within an `NPC` namespace, so i can save some space on class names, while not messing with other same-called classes in the future.
`List` and `Dictionary` are from `System.Collections.Generic`.
`Action` is from `System`.

Markdown editors are recommended for reading this. Try Obsidian, for example.

---

# AppearanceManager
> Inherits `Object`.

## Properties
### _public_ `Color` color
Temporary test appearance property. Used to replace `Renderer`'s material.

## Methods
### _public_ `void` Generate(`NonPlayableCharacter` character)
Creates a random appearance for given `character`.
### _public_ AppearanceManager(`NonPlayableCharacter` character, `bool` dontGenerateRandom = false) _(constructor)_
Creates a new appearance manager instance. Set `dontGenerateRandom` to true if you want to set up appearance manually.
### _public_ `void` Apply(`NonPlayableCharacter` character)
Applies properties to given `character`.


# Bark
> Inherits `MonoBehaviour`

A world space popup that should appear when the player interacts with an NPC.


# BehaviorManager
> Inherits `Object`.

A data-driven class that will store and manage NPC's tasks and plans on specified calls.

## Enums
### EmotionalState
- Normal
- Scared

## Properties
### _private_ `List<Task>` tasks
Planned actions.
### _private_ `int` currentTaskIndex
A pointer within `List<Task>`.
### _private_ `EmotionalState` emotionalState
Current emotional state of the character.

## Methods
### _public_ BehaviorManager(`NonPlayableCharacter` character, `List<Task>` _tasks)
Creates an instance of `BehaviorManager` based on given tasks.
### _public_ BehaviorManager(`NonPlayableCharacter` character, `int` generatedTasksAmount)
Creates an instance of `BehaviorManager` and generates random tasks of given amount for it.
### _public_ `Task?` GetCurrentTask()
Returns current NPC's task or null.
### _public_ `List<Task>` GetTasks()
Returns the unlinked copy of `tasks` (in other words, returns read-only `tasks`).
### _public_ `bool` TryStartNextTask(`bool` force = false)
If current task can be completed (or if `force` flag is on), increases `currentTaskIndex` and returns true. Else, returns false and stays on this task.
### _public_ `void` ClearTasks()
Clears `tasks`.
### _public_ `void` AddTask(`Task` task)
Appends `task` to `tasks`.
### _public_ `void` Scare(`Vector3` scarePoint, `float` distanceToGetAway, `bool` overwritesCurrentScare = false)
Replaces existing tasks with an immediate evasion task (to get away from given point as fast as possible). If `overwritesCurrentScare` is false, it cannot scare an already scared NPC.
### _public_ `void` Scare(`GameObject` scareObject, `float` distanceToGetAway, `bool` overwritesCurrentScare = false)
Alias of Scare(`Transform` scareObjectTransform, `float` distanceToGetAway), with `scareObjectTransform` taken from `scareObject.transform`.
### _public_ `void` Scare(`Transform` scareObjectTransform, `float` distanceToGetAway, `bool` overwritesCurrentScare = false)
Replaces existing tasks with an immediate evasion task (to get away from given object as fast as possible). Sets `emotionalState` to `EmotionalState.Scared`. If `overwritesCurrentScare` is false, it cannot scare an already scared NPC.
### _public_ `void` ResetEmotionalState()
Sets `emotionalState` to `EmotionalState.Normal`.
### _public_ `EmotionalState` GetEmotionalState()
Returns `emotionalState`.


# MoveTask
> Inherits `Task`.

Task subtype used for moving toward a set point in space. This point should be reachable, or else the character will be infinitely moving towards it.

## Properties
### _private_ `Vector3` TargetMovementPoint
The character has to move in direction towards this point.
### _private_ `float` AcceptableRadius
Task can be completed once distance to `TargetMovementPoint` is less than `AcceptableRadius`.

## Methods
### _public_ MoveTask(`Vector3` pointOfInsterest) _(constructor)_
Create MoveTask, taking `pointOfInterest` as the point where the character will try to move to.


# NonPlayableCharacter
> Inherits `Monobehavior`.

Main class for all `GameObject`s that should be considered NPCs. Just adding it to a `GameObject` will not be enough, there's a bunch of properties that should be accounted for. This is why `NonPlayableCharacter`s should be instantiated, not created.

NPCs should be a unifying class for both random citizens, targets, police, and whatever else type will come later. How they look, what is their role, what points of interest should lead them, how would they react to various player activities - all of it is defined in `persona`.

While `behavior` is a controller of their task management. It decides, what does the character do now, what animation should they use, and what will they do next. This is their brain.

`NonPlayableCharacter` is designed to be autonomous, but there also should be few hooks for other classes to influence the character with.

Requires `NavMeshAgent` component.

## Properties
### _private_ `NavMeshAgent` navAgent
### _private_ `Persona` persona
### _private_ `BehaviorManager` behavior
### _\[SerializeField\]_ _private_ `float` defaultDistanceToGetAway
When scared, this distance is used to estimate how far should this NPC run to evade its source of scare.
### _\[SerializeField\]_ _private_ `float` defaultWalkSpeed
Default speed of walking (used by `navAgent`).
### _\[SerializeField\]_ _private_ `float` defaultRunSpeed
Default speed of fleeing from a thread (used by `navAgent`).
### _\[SerializeField\]_ _private_ `List<string>` barksWhenNormal
Text fields of barks that this NPC can give out on interaction, if current emotional state is normal.
### _\[SerializeField\]_ _private_ `List<string>` barksWhenScared
Text fields of barks that this NPC can give out on interaction, if current emotional state is scared.
### _\[SerializeField\]_ _private_ `Bark` barkPrefab
Prefab that is used for bark (short phrase) instantiation.
### _\[SerializeField\]_ _private_ `Vector3` barkSpawnOffset
When instantiated, a `Bark` will spawn with given offset from NPC's transform.
### _private_ `Bark` currentBark
An inner variable used for tracking currently exiting bark. There should be only one active bark per NPC.
### _public_ `string` InteractionPrompt
See `IInteractable`.

## Methods
### _public_ `void` ApplyPersona(`Persona` newPersona)
Overrides current `persona` with `newPersona` and reapplies all its settings.
### _public_ `void` Scare(`Vector3` scarePoint, `float` distanceToGetAway)
Changes NPCs current behavior with an immediate evasion task (to get away from given point as fast as possible).
### _public_ `void` Scare(`GameObject` scareObject, `float` distanceToGetAway)
Changes NPCs current behavior with an immediate evasion task (to get away from given object as fast as possible).
### _public_ `void` Scare(`Transform` scareObjectTransform, `float` distanceToGetAway)
Alias of Scare(`GameObject` scareObject, `float` distanceToGetAway).
### _public_ `void` SwitchToRun()
Changes current speed to `defaultRunSpeed`.
### _public_ `void` SwitchToWalk()
Changes current speed to `defaultWalkSpeed`.
### _public_ `List<Task>` GetTasks()
Alias of `BehaviorManager.GetTasks()` for `behavior`.
### _public_ `Task` GetCurrentTask()
Alias of `BehaviorManager.GetCurrentTask()` for `behavior`.
### _public_ `voic` SetNavMeshAgentAvoidancePriority(`int` priority)
Self-explainatory.
### _public_ `void` Interact
See `IInteractable`. Creates a bark if bark doesn't exist yet.
### _private_ `void` CreateBark
Instantiates `barkPrefab` with a random string from `barksWhen*` (depends on emotional state).

# NPCManager
> Inherits `Monobehavior`.

Designed to be a singleton, this is a script that you'd like to use to create new NPCs on the map.

## Properties
### _\[SerializeField\]_ _private_ `GameObject` prefab
A prefab to be set before running the scene. Used for instantiating new NPCs.
### _private_ `List<NonPlayableCharacter>` instances
All NPCs created by this NPCManager.
### _public_ _event_ `Action<NonPlayableCharacter>` OnSpawnedInstance
An event that is invoked right after an instance have been spawned using this manager.
### _public_ _event_ `Action<NonPlayableCharacter>` OnRemovedInstance
An event that is invoked right before an instance have been removed from this manager's `instances`.
### _\[SerializeField\]_ _private_ `int` minimumNPCAmount
If there's less than `minimumNPCAmount` in `instances`, spawns new NPCs automatically if `autoSpawn` is `true`.
### _\[SerializeField\]_ _private_ `bool` autoSpawn
If there's less than `minimumNPCAmount` in `instances`, spawns new NPCs automatically if `autoSpawn` is `true`.

## Methods
### _public_ `List<NonPlayableCharacter>` GetAllInstances()
Returns `instances` contents.
### _public_ `List<GameObject>` GetAllInstanceGameObjects()
Returns `GameObject`s of each `instances` entry.
### _public_ `int` GetInstancesAmount()
Returns length of `instances`.
### _public_ `NonPlayableCharacter?` GetInstanceByIndex(`int` x)
Returns `instances[x]` or null if doesn't exist.
### _public_ `NonPlayableCharacter` Spawn(`Persona` persona = null)
Creates and returns a new `NonPlayableCharacter` instance. If `persona` is specified, it's gonna be used instead of default (random) character creation.
### _public_ `void` Remove(`NonPlayableCharacter` instance)
Removes `instance` from the playing scene.


# Persona
> Inherits `Object`.

A data-driven class used by `NonPlayableCharacter` to store information about character's role, appearance, etc.

## Enums
### Role
- Citizen
- \<More coming soon\>

## Properties
### _public_ `AppearanceManager` appearance
### _public_ `Role` role

## Methods
### _public_ `void` Generate(`NonPlayableCharacter` character)
Creates a random persona for `character`.
### _public_ Persona(`NonPlayableCharacter` character, `Role` _role = Role.Citizen, `AppearanceManager` _appearance = null) _(constructor)_
Creates persona for given `character` with given `role` and given `_appearance`. If `_appearance` is not set, it will be generated.


# PointOfInterest
> Inherits `RangedPositionPointer`.

Component used for task generation for NPC. Add this script to those game objects that should be a point of interest for some NPCs.

# Task
> Inherits `Object`.

Base class for NPC tasks. It can be moving, fleeing, attacking a target, etc. As a bare minimum, all NPCs should be able to move between points of interest.

## Properties
### _private_ `bool` shouldAvoidOthers
A flag for whether while doing this task the character should avoid other characters.

## Methods
### _public_ _virtual_ `bool` CanBeCompleted()
Returns whether this task's requirements were met. Must be overridden by inheriting classes.
### _public_ _virtual_ `Vector3?` GetMovementPoint()
Must be overriden by inheriting classes. Returns null by default.
