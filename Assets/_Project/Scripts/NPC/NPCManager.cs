using UnityEngine;
using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine.AI;

namespace NPC
{
    public class NPCManager : MonoSingleton<NPCManager>
    {
        [SerializeField] private float randomSpawnRadius = 100f;
        [SerializeField] private NonPlayableCharacter prefab;
        private List<NonPlayableCharacter> instances = new();
        public event Action<NonPlayableCharacter> OnSpawnedInstance;
        public event Action<NonPlayableCharacter> OnRemovedInstance;
        [SerializeField] private int minimumNPCAmount = 10;
        [SerializeField] private bool autoSpawn = true;
        private int lastNPCAvoidancePriority = -1;

        private void Update()
        {
            RemoveDestroyedInstances();
            if (autoSpawn && prefab != null)
            {
                if (instances.Count < minimumNPCAmount)
                {
                    SpawnAtRandomPosition();
                }
            }
        }

        private void RemoveDestroyedInstances()
        {
            for (int i = 0; i < instances.Count; )
            {
                NonPlayableCharacter npc = instances[i];
                if (!npc) Remove(npc);
                else i++;
            }
        }
        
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

        public NonPlayableCharacter SpawnAtRandomPosition(Persona persona = null)
        {
            return SpawnAtRandomPosition(transform.position, 0f, randomSpawnRadius, persona);
        }

        public NonPlayableCharacter SpawnAtRandomPosition(Vector3 centerPoint, float minOffsetRadius, float maxOffsetRadius, Persona persona = null)
        {
            Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * (
                minOffsetRadius + Mathf.Sqrt(UnityEngine.Random.value) * (maxOffsetRadius - minOffsetRadius)
            );
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection + centerPoint, out hit, randomSpawnRadius, NavMesh.AllAreas);
            return Spawn(hit.position, persona);
        }
        
        public NonPlayableCharacter Spawn(Vector3 position, Persona persona = null)
        {
            NonPlayableCharacter instance = Instantiate(prefab, position, Quaternion.identity);
            instances.Add(instance);
            if (persona != null)
            {
                instance.ApplyPersona(persona);
            }
            instance.SetNavMeshAgentAvoidancePriority(++lastNPCAvoidancePriority);
            OnSpawnedInstance?.Invoke(instance);
            return instance;
        }

        public void Remove(NonPlayableCharacter instance)
        {
            if (instances.Contains(instance))
            {
                OnRemovedInstance?.Invoke(instance);
                instances.Remove(instance);
            }
            if (instance) Destroy(instance.gameObject);
        }

        public void RemoveAll()
        {
            foreach (NonPlayableCharacter instance in instances)
            {
                OnRemovedInstance?.Invoke(instance);
                if (instance) Destroy(instance.gameObject);
            }
            instances.Clear();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(transform.position, randomSpawnRadius);
        }
    }
}