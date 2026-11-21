using UnityEngine;

namespace NPC
{
    class NPCManagerTest : MonoBehaviour
    {
        [SerializeField] private NPCManager npcManager;

        private void Start()
        {
            Debug.LogWarning("NPCManagerTest exists in the scene. Do not use it production-wise.");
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