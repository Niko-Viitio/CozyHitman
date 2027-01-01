using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

namespace NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NonPlayableCharacter : MonoBehaviour, IInteractable, IDamageable
    {
        private NavMeshAgent navAgent;
        private Persona persona;
        private BehaviorManager behavior;
        [SerializeField] private Rigidbody rigidBody;
        
        [SerializeField] private float defaultDistanceToGetAway = 50f;
        [SerializeField] private float defaultWalkSpeed = 3.5f; 
        [SerializeField] private float defaultRunSpeed = 7f;
        
        // TODO: THESE SHOULD BE REPLACED LATER CUZ HARDCODED LISTS SUCK
        [SerializeField] private List<string> barksWhenNormal = new();
        [SerializeField] private List<string> barksWhenScared = new();
        [SerializeField] private Bark barkPrefab;
        [SerializeField] private Vector3 barkSpawnOffset;
        private Bark currentBark = null;

        [SerializeField, Min(0)] private int lootMoney = 25;
        private bool hasBeenLooted;

        public string InteractionPrompt
        {
            get
            {
                if (isDead)
                {
                    return !hasBeenLooted && lootMoney > 0
                        ? $"E — Loot ${lootMoney}"
                        : "";
                }

                ArmsDealerInteractable dealer =
                    GetComponent<ArmsDealerInteractable>();

                return dealer != null && dealer.isActiveAndEnabled
                    ? dealer.InteractionPrompt
                    : "";
            }
        }

        [SerializeField] private float health = 100f;
        public event System.Action<HitData> HasDied;
        public event System.Action<bool> VocalizationRequested;
        private bool isDead = false;
        public bool IsDead => isDead;

        private void Awake()
        {
            navAgent = GetComponent<NavMeshAgent>();
            persona ??= new(this);
            behavior ??= new(this, 4, true);
            HasDied += (HitData hitData) =>
            {
                if (rigidBody != null)
                {
                    navAgent.enabled = false;
                    rigidBody.isKinematic = false;
                    rigidBody.AddForce(
                    hitData.hitDirection.normalized * 1.5f,
                    ForceMode.VelocityChange);
                }
                
            };
        }

        private void Start()
        {
            navAgent.destination = Vector3.zero;
            ApplyCurrentTask();
        }

        private void Update()
        {
            if (isDead)
            {
                return;
            }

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
            if (!navAgent) return;
            if (!navAgent.isActiveAndEnabled) return;
            if (!navAgent.isOnNavMesh) return;
            Vector3 newDestination = behavior.GetCurrentTask()?.GetMovementPoint(this) ?? navAgent.destination;
            if (navAgent.destination != newDestination) navAgent.destination = newDestination;
        }
        
        public void ApplyPersona(Persona newPersona)
        {
            persona = newPersona;
            persona.Apply(this);
        }

        // Starts an accepted scare reaction and requests alarmed audio.
        public void Scare(Vector3 scarePoint, float? distanceToGetAway = null, bool overwritesCurrentScare = false)
        {
            if (isDead)
            {
                return;
            }

            if (behavior.GetEmotionalState() == BehaviorManager.EmotionalState.Scared && !overwritesCurrentScare) return;
            behavior.Scare(scarePoint, distanceToGetAway ?? defaultDistanceToGetAway);
            behavior.AddTask(new DespawnTask());
            VocalizationRequested?.Invoke(true);
            ApplyCurrentTask();
        }

        public void Scare(GameObject scareObject, float? distanceToGetAway = null, bool overwritesCurrentScare = false)
        {
            if (isDead)
            {
                return;
            }

            Scare(scareObject.transform, distanceToGetAway, overwritesCurrentScare);
        }

        // Starts an accepted scare reaction and requests alarmed audio.
        public void Scare(Transform scareObjectTransform, float? distanceToGetAway = null, bool overwritesCurrentScare = false)
        {
            if (isDead)
            {
                return;
            }

            if (behavior.GetEmotionalState() == BehaviorManager.EmotionalState.Scared && !overwritesCurrentScare) return;
            behavior.Scare(scareObjectTransform, distanceToGetAway ?? defaultDistanceToGetAway);
            behavior.AddTask(new DespawnTask());
            VocalizationRequested?.Invoke(true);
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
        public void Interact(PlayerInteractor interactor)
        {
            if (!isDead)
            {
                ArmsDealerInteractable dealer =
                 GetComponent<ArmsDealerInteractable>();

                if (dealer != null && dealer.isActiveAndEnabled)
                {
                    dealer.Interact(interactor);
                    return;
                }


                if (!currentBark)
                {
                    CreateBark();
                }

                return;
            }

            if (hasBeenLooted || lootMoney <= 0 || interactor == null)
            {
                return;
            }

            PlayerWallet wallet =
                interactor.GetComponentInParent<PlayerWallet>();

            if (wallet == null)
            {
                interactor.ShowFeedback("Player wallet is unavailable");
                return;
            }

            if (!wallet.TryAddMoney(lootMoney))
            {
                return;
            }

            hasBeenLooted = true;
            interactor.ShowFeedback($"Collected ${lootMoney}");
        }

        // Creates a text reaction and requests matching vocal audio.
        private void CreateBark()
        {
            Bark bark = Instantiate(barkPrefab, transform.position + barkSpawnOffset, Quaternion.identity);
            List<string> stringsBank = new();
            switch (behavior.GetEmotionalState())
            {
                case BehaviorManager.EmotionalState.Normal:
                    stringsBank = barksWhenNormal;
                    break;
                case BehaviorManager.EmotionalState.Scared:
                    stringsBank = barksWhenScared;
                    break;
            }
            if (stringsBank.Count > 0)
            {
                string text = stringsBank[Random.Range(0, stringsBank.Count)];
                bark.SetText(text);
            }
            bark.transform.parent = transform;
            currentBark = bark;
            VocalizationRequested?.Invoke(
                behavior.GetEmotionalState() ==
                BehaviorManager.EmotionalState.Scared);
        }
        public void TakeHit(HitData hitData)
        {
            if (isDead)
            {
                return;
            }

            health -= hitData.inflictedDamage;

            if (health <= 0)
            {
                isDead = true;
                navAgent.enabled = false;
                HasDied?.Invoke(hitData);
            }
        }

        

    }
}



