The whole NPC Framework is done within an `NPC` namespace, so i can save some space on class names, while not messing with other same-called classes in the future.
`List` and `Dictionary` are from `System.Generic.Collections`.
`Action` is from `System`.

Markdown editors recommended for reading this. Try Obsidian, for example.

# NPCManager
> Inherits `Monobehavior`.

Designed to be a singleton, this is a script that you'd like to use to create new NPCs on the map.

## Properties
### _\[SerializedField\]_ _private_ `GameObject` prefab
A prefab to be set before running the scene. Used for instantiating new NPCs.
### _private_ `List<NonPlayableCharacter>` instances
All NPCs created by this NPCManager.
### _public_ _event_ `Action<NonPlayableCharacter>` OnSpawnedInstance
### _public_ _event_ `Action<NonPlayableCharacter>` OnRemovedInstance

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

# NonPlayableCharacter
> Inherits `Monobehavior`.

Main class for all `GameObject`s that should be considered NPCs. Just adding it to a `GameObject` will not be enough, there's a bunch of properties that should be accounted for. This is why `NonPlayableCharacter`s should be instantiated, not created.

NPCs should be a unifying class for both random citizens, targets, police, and whatever else type will come later. How they look, what is their role, what points of interest should lead them, how would they react to various player activities - all of it is defined in `persona`.

While `behavior` is a controller of their task management. It decides, what does the character do now, what animation should they use, and what will they do next. This is their brain.

`NonPlayableCharacter` is designed to be autonomous, but there also should be few hooks for other classes to influence the character with.

## Properties
### _private_ `Persona` persona
### _private_ `BehaviorManager` behavior

## Methods
### _public_ `void` ApplyPersona(`Persona` newPersona)
Overrides current `persona` with `newPersona` and reapplies all its settings.
### _public_ `void` Move(`float` delta)
Moves the character according to `behavior`.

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

# BehaviorManager
> Inherits `Object`.

A data-driven class that will store and manage NPC's tasks and plans on specified calls.

## Properties
### _private_ `List<Task>` tasks
Planned actions.
### _private_ `int` currentTaskIndex
A pointer within `List<Task>`.

## Methods
### _public_ `Task?` GetCurrentTask()
Returns current NPC's task or null.
### _public_ `bool` StartNextTask(`bool` force = true)
If current task can be completed (or if `force` flag is on), increases `currentTaskIndex` and returns true. Else, returns false and stays on this task.

# Task
> Inherits `Object`.

Base class for NPC tasks. It can be moving, fleeing, attacking a target, etc. As a bare minimum, all NPCs should be able to move between points of interest.

## Properties
### _private_ `bool` shouldAvoidOthers
A flag for whether while doing this task the character should avoid other characters.

## Methods
### _virtual_ _public_ `bool` CanBeCompleted()
Returns whether this task's requirements were met. Must be overridden by inheriting classes.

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

---

# TODO
- Later on, for performance purposes, implement an object pool pushing/popping instead of a instantiating/destroying NPCs every time.
- Limit NPCs creation by a hard quantity limit.
- Add behavioral quirks to `Persona`.