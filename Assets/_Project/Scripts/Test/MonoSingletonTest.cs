using UnityEngine;

public class MonoSingletonTest : MonoSingleton<MonoSingletonTest>
{
    [SerializeField] private bool dontDestroyOnLoad;
    
    void Start()
    {
        Debug.Log($"{name} ({typeof(MonoSingletonTest)}) was started.");
    }

    protected override void Initialize()
    {
        base.Initialize();
        Debug.Log($"{name} ({typeof(MonoSingletonTest)}) was initialized.");
        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
            Debug.Log($"{name} ({typeof(MonoSingletonTest)}) will not be destroyed on load.");
        }
    }
}
