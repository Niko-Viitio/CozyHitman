# MonoSingleton<T>

MonoSingleton is an abstract class for MonoBehavior singletons.

To make your MonoBehavior-inherited class a singleton one, change its inherited class from MonoBehavior to MonoSingleton<T> (where T is your class name). For example, `class NPCManager : MonoSingleton<NPCManager>` instead of `class NPCManager : MonoBehavior`.

## Properties
### _public_ `T` Instance
Returns an instance of `T` class active in current scene, or creates if one doesn't exist in current scene.
It is recommended to create your own instances of your class in the scene, but if you skipped this, getting `Instance` is guaranteed to return an instance of `T`.
## Methods
### _protected_ _virtual_ `void` Initialize()
Called on `Instance`'s Awake or first `Instance` getting if hadn't exist in the scene. If your class requires implementing own `Awake` method, implement override `Initialize` instead.
If you want `Instance` to sustain on scene change, add `DontDestroyOnLoad(gameObject)` to `Initialize`.
### _protected_ _virtual_ `void` OnDestroy()
Resets `Instance`. Can be overriden, but not recommended.
### _protected_ _virtual_ `void` OnApplicationQuit()
Resets `Instance`. Can be overriden, but not recommended.