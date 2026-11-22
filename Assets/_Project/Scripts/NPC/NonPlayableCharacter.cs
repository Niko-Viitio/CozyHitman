using System;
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
        
        [SerializeField] private float defaultDistanceToGetAway;
        [SerializeField] private float defaultWalkSpeed;
        [SerializeField] private float defaultRunSpeed;

        private void Start()
        {
            navAgent = GetComponent<NavMeshAgent>();
            navAgent.destination = Vector3.zero;
            persona ??= new(this);
            behavior ??= new(this, 4, true);
            ApplyCurrentTask();
        }

        private void Update()
        {
            UpdateNavAgentDestination();
            TryStartNextTask();
        }

        private void ApplyCurrentTask()
        {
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
            ApplyCurrentTask();
        }

        public void Scare(GameObject scareObject, float? distanceToGetAway = null)
        {
            behavior.Scare(scareObject, distanceToGetAway ?? defaultDistanceToGetAway);
            ApplyCurrentTask();
        }

        public void Scare(Transform scareObjectTransform, float? distanceToGetAway = null)
        {
            behavior.Scare(scareObjectTransform, distanceToGetAway ?? defaultDistanceToGetAway);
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
    }
}