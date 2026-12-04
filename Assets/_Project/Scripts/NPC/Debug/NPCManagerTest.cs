using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NPC
{
    class NPCManagerTest : MonoBehaviour
    {
        [SerializeField] private NPCManager npcManager;
        [SerializeField] private TMP_Text tasksData;
        private NonPlayableCharacter selectedNPC;
        [SerializeField] private AttackVariant testAttackVariant;

        private void Start()
        {
            Debug.LogWarning("NPCManagerTest exists in the scene. Do not use it production-wise.");
        }

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Click();
            }

            UpdateTasksUI();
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

        private void Click()
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            AttackResults attackResults = testAttackVariant.Attack(ray.origin, ray.direction);
            Debug.Log($"Performed attack. Hit objects: {string.Join(", ", attackResults.hitObjects)} | Ray: {attackResults.ray.Value}");
            foreach (NonPlayableCharacter npc in npcManager.GetAllInstances())
            {
                npc.Scare(ray.origin);
            }
        }

        private void UpdateTasksUI()
        {
            if (!tasksData) return;
            if (!selectedNPC) return;
            tasksData.text = "";
            foreach (Task task in selectedNPC.GetTasks())
            {
                tasksData.text += task + "\n";
            }
            if (tasksData.text == "")
            {
                tasksData.text = "No tasks found";
            }
            else
            {
                tasksData.text += $"\nCurrent: {selectedNPC.GetCurrentTask()}";
            }
        }
    }
}