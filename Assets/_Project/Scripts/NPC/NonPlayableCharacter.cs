using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

namespace NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NonPlayableCharacter : MonoBehaviour
    {
        private NavMeshAgent navAgent;
        private Persona persona;
        private BehaviorManager behavior;
        
        [SerializeField] private float defaultDistanceToGetAway = 50f;
        [SerializeField] private float defaultWalkSpeed = 3.5f; 
        [SerializeField] private float defaultRunSpeed = 7f;

        private void Awake()
        {
            navAgent = GetComponent<NavMeshAgent>();
            persona ??= new(this);
            behavior ??= new(this, 4, true);
        }

        private void Start()
        {
            navAgent.destination = Vector3.zero;
            ApplyCurrentTask();
        }

        private void Update()
        {
            UpdateNavAgentDestination();
            TryStartNextTask();
        }

        private void ApplyCurrentTask()
        {
            if (behavior.GetCurrentTask() is DespawnTask)
            {
                Destroy(gameObject); return;
            }
            UpdateNavAgentDestination();
            if (behavior.GetCurrentTask() is EvadeTask)
            {
                SwitchToRun();
            }
            else
            {
                SwitchToWalk();
            }
        }
        
        private bool TryStartNextTask(bool force = false)
        {
            if (behavior.TryStartNextTask(this, force))
            {
                ApplyCurrentTask();
                return true;
            }

            return false;
        }

        private void UpdateNavAgentDestination()
        {
            Vector3 newDestination = behavior.GetCurrentTask()?.GetMovementPoint(this) ?? navAgent.destination;
            if (navAgent.destination != newDestination) navAgent.destination = newDestination;
        }
        
        public void ApplyPersona(Persona newPersona)
        {
            persona = newPersona;
            persona.Apply(this);
        }

        public void Scare(Vector3 scarePoint, float? distanceToGetAway = null)
        {
            behavior.Scare(scarePoint, distanceToGetAway ?? defaultDistanceToGetAway);
            behavior.AddTask(new DespawnTask());
            ApplyCurrentTask();
        }

        public void Scare(GameObject scareObject, float? distanceToGetAway = null)
        {
            behavior.Scare(scareObject, distanceToGetAway ?? defaultDistanceToGetAway);
            behavior.AddTask(new DespawnTask());
            ApplyCurrentTask();
        }

        public void Scare(Transform scareObjectTransform, float? distanceToGetAway = null)
        {
            behavior.Scare(scareObjectTransform, distanceToGetAway ?? defaultDistanceToGetAway);
            behavior.AddTask(new DespawnTask());
            ApplyCurrentTask();
        }

        public void SwitchToRun()
        {
            navAgent.speed = defaultRunSpeed;
        }

        public void SwitchToWalk()
        {
            navAgent.speed = defaultWalkSpeed;
        }

        public List<Task> GetTasks()
        {
            return behavior.GetTasks();
        }

        [CanBeNull]
        public Task GetCurrentTask()
        {
            return behavior.GetCurrentTask();
        }

        public void SetNavMeshAgentAvoidancePriority(int priority)
        {
            navAgent.avoidancePriority = priority;
        }
    }
}