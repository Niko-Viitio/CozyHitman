using System;
using UnityEngine;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    private static T privInstance;
    private bool instanceWasInitialized = false;
    private static bool isQuitting = false;

    public static T Instance
    {
        get
        {
            if (isQuitting) return null;
            if (privInstance == null)
            {
                privInstance = GameObject.FindAnyObjectByType<T>();
                if (privInstance == null)
                {
                    privInstance = CreateInstance();
                    Debug.Log($"An instance of {typeof(T)} was requested, but none found in the scene. Created a new {typeof(T)}.");
                }
                if (!privInstance.instanceWasInitialized)
                {
                    privInstance.Initialize();
                    privInstance.instanceWasInitialized = true;
                }
            }
            return privInstance;
        }
    }

    private static T CreateInstance()
    {
        T tempInstance = new GameObject(
            typeof(T).ToString(),
            typeof(T)
        ).GetComponent<T>();
        
        return tempInstance;
    }
    
    private void Awake()
    {
        if (privInstance == null)
        {
            privInstance = this as T;
        } else if (privInstance != this)
        {
            DestroyImmediate(gameObject);
            return;
        }
        if (!privInstance.instanceWasInitialized)
        {
            privInstance.Initialize();
            privInstance.instanceWasInitialized = true;
        }
    }

    protected virtual void Initialize()
    {
    }

    protected virtual void OnDestroy()
    {
        if (privInstance == this)
        {
            privInstance = null;
        }
    }
    
    protected virtual void OnApplicationQuit()
    {
        isQuitting = true;
        privInstance = null;
    }
}
