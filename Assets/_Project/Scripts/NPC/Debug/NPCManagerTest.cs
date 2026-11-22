using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NPC
{
    class NPCManagerTest : MonoBehaviour
    {
        [SerializeField] private NPCManager npcManager;

        private void Start()
        {
            Debug.LogWarning("NPCManagerTest exists in the scene. Do not use it production-wise.");
        }

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    Vector3 scarePoint = hit.point;

                    foreach (NonPlayableCharacter npc in npcManager.GetAllInstances())
                    {
                        npc.Scare(scarePoint);
                    }
                    
                    Debug.Log($"Scared all NPCs on {scarePoint}");
                }
            }
        }

        public void SpawnRandomNPCs(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                npcManager.SpawnAtRandomPosition(null);
            }
        }

        public void RemoveAllNPCs()
        {
            npcManager.RemoveAll();
        }
    }
}