using UnityEngine;
using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace NPC
{
    public class NPCManager : MonoBehaviour
    {
        [SerializeField] private NonPlayableCharacter prefab;
        private List<NonPlayableCharacter> instances;
        public event Action<NonPlayableCharacter> OnSpawnedInstance;
        public event Action<NonPlayableCharacter> OnRemovedInstance;
    
        public List<NonPlayableCharacter> GetAllInstances()
        {
            return instances;
        }
    
        public List<GameObject> GetAllInstanceGameObjects()
        {
            return instances.ConvertAll(npc => npc.gameObject);
        }
    
        public int GetInstancesAmount()
        {
            return instances.Count;
        }
    
        [CanBeNull] public NonPlayableCharacter GetInstanceByIndex(int index)
        {
            return index < instances.Count ? instances[index] : null;
        }

        public void _Spawn(GameObject parent)
        {
            Spawn(parent.transform, null);
        }
        
        public NonPlayableCharacter Spawn(Transform parent, Persona persona)
        {
            NonPlayableCharacter instance = Instantiate(prefab, parent);
            instances.Add(instance);
            if (persona != null)
            {
                instance.ApplyPersona(persona);
            }
            return instance;
        }

        public void Remove(NonPlayableCharacter instance)
        {
            if (instances.Contains(instance))
            {
                instances.Remove(instance);
            }
            Destroy(instance.gameObject);
        }
    }
}