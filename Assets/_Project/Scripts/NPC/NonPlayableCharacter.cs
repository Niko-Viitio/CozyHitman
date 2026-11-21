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
        
        public void ApplyPersona(Persona newPersona)
        {
            persona = newPersona;
            persona.Apply(this);
        }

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
            //Debug.Log(behavior.GetCurrentTask() + " : " + behavior.GetCurrentTask()?.GetMovementPoint() + " / " + transform.position);
            TryStartNextTask();
        }

        private void ApplyCurrentTask()
        {
            navAgent.destination = behavior.GetCurrentTask()?.GetMovementPoint() ?? Vector3.zero;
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
    }
}