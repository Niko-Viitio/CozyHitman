using UnityEngine;

public class MonoSingletonTest : MonoSingleton<MonoSingletonTest>
{
    void Start()
    {
        Debug.Log($"Hi! I'm {name} ({typeof(MonoSingletonTest)}).");
    }
}
