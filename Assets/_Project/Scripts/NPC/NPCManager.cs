using UnityEngine;
using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine.AI;

namespace NPC
{
    public class NPCManager : MonoBehaviour
    {
        [SerializeField] private float randomSpawnRadius = 100f;
        [SerializeField] private NonPlayableCharacter prefab;
        private List<NonPlayableCharacter> instances = new();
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

        public NonPlayableCharacter SpawnAtRandomPosition([CanBeNull] Persona persona)
        {
            Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * randomSpawnRadius;
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection + transform.position, out hit, randomSpawnRadius, NavMesh.AllAreas);
            return Spawn(hit.position, persona);
        }

        public NonPlayableCharacter SpawnAtRandomPosition(Vector3 centerPoint, float minOffsetRadius, float maxOffsetRadius, [CanBeNull] Persona persona)
        {
            Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * (
                minOffsetRadius + Mathf.Sqrt(UnityEngine.Random.value) * (maxOffsetRadius - minOffsetRadius)
            );
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection + centerPoint, out hit, randomSpawnRadius, NavMesh.AllAreas);
            return Spawn(hit.position, persona);
        }
        
        public NonPlayableCharacter Spawn(Transform parent, [CanBeNull] Persona persona)
        {
            return Spawn(parent.position, persona);
        }
        
        public NonPlayableCharacter Spawn(Vector3 position, [CanBeNull] Persona persona)
        {
            NonPlayableCharacter instance = Instantiate(prefab, position, Quaternion.identity);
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

        public void RemoveAll()
        {
            foreach (NonPlayableCharacter instance in instances)
            {
                Destroy(instance.gameObject);
            }
            instances.Clear();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(transform.position, randomSpawnRadius);
        }
    }
}