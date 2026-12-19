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
        private Dictionary<Persona.Role, List<NonPlayableCharacter>> instances = new();
        public event Action<NonPlayableCharacter> OnSpawnedInstance;
        public event Action<NonPlayableCharacter> OnRemovedInstance;
        [SerializeField] private RoleValues<int> minimumNpcAmounts;
        [SerializeField] private RoleValues<AppearancePreset> NpcAppearancePresets;
        [SerializeField] private bool autoSpawn = true;
        private int lastNPCAvoidancePriority = -1;

        [Serializable]
        private struct RoleValues<T>
        {
            public T citizen;
            public T police;
        }

        protected override void Initialize()
        {
            foreach (Persona.Role role in Enum.GetValues(typeof(Persona.Role)))
            {
                instances.Add(role, new List<NonPlayableCharacter>());
            }
        }
        
        private void Update()
        {
            RemoveDestroyedInstances();
            if (autoSpawn && prefab)
            {
                if (GetInstancesAmount(Persona.Role.Citizen) < minimumNpcAmounts.citizen)
                {
                    SpawnAtRandomPosition(new Persona(Persona.Role.Citizen, new AppearanceManager(NpcAppearancePresets.citizen)));
                }
                else if (GetInstancesAmount(Persona.Role.Police) < minimumNpcAmounts.police)
                {
                    SpawnAtRandomPosition(new Persona(Persona.Role.Police, new AppearanceManager(NpcAppearancePresets.police)));
                }
            }
        }

        private void RemoveDestroyedInstances()
        {
            foreach (Persona.Role role in Enum.GetValues(typeof(Persona.Role)))
            {
                List<NonPlayableCharacter> roleInstances = instances[role];
                for (int i = 0; i < roleInstances.Count; )
                {
                    NonPlayableCharacter npc = roleInstances[i];
                    if (!npc) Remove(npc);
                    else i++;
                }
            }
        }
        
        public List<NonPlayableCharacter> GetAllInstances()
        {
            int amount = GetInstancesAmount();
            List<NonPlayableCharacter> _instances = new(amount);
            foreach (Persona.Role role in Enum.GetValues(typeof(Persona.Role))) _instances.AddRange(instances[role]);
            return _instances;
        }
        
        public List<NonPlayableCharacter> GetAllInstances(Persona.Role specificRole)
        {
            return instances[specificRole];
        }

        public Dictionary<Persona.Role, List<NonPlayableCharacter>> GetInstancesByRoles()
        {
            return instances;
        }
    
        public int GetInstancesAmount()
        {
            int amount = 0;
            foreach (Persona.Role role in Enum.GetValues(typeof(Persona.Role))) amount += instances[role].Count;
            return amount;
        }
    
        public int GetInstancesAmount(Persona.Role specificRole)
        {
            return instances[specificRole].Count;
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
            persona ??= new Persona();
            instance.ApplyPersona(persona);
            instance.SetNavMeshAgentAvoidancePriority(++lastNPCAvoidancePriority);
            instances[persona.GetRole()].Add(instance);
            OnSpawnedInstance?.Invoke(instance);
            return instance;
        }

        public void Remove(NonPlayableCharacter instance)
        {
            if (instances[instance.Persona.GetRole()].Contains(instance))
            {
                OnRemovedInstance?.Invoke(instance);
                instances[instance.Persona.GetRole()].Remove(instance);
            }
            if (instance) Destroy(instance.gameObject);
        }

        public void RemoveAll()
        {
            foreach (Persona.Role role in Enum.GetValues(typeof(Persona.Role)))
            {
                foreach (NonPlayableCharacter instance in instances[role])
                {
                    OnRemovedInstance?.Invoke(instance);
                    if (instance) Destroy(instance.gameObject);
                }
                instances.Clear();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(transform.position, randomSpawnRadius);
        }
    }
}