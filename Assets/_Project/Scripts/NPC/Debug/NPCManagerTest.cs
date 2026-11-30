using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NPC
{
    class NPCManagerTest : MonoBehaviour
    {
        [SerializeField] private NPCManager npcManager;
        [SerializeField] private TMP_Text tasksData;
        private NonPlayableCharacter selectedNPC;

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
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                NonPlayableCharacter character = hit.collider.GetComponent<NonPlayableCharacter>();
                if (character)
                {
                    selectedNPC = character;
                    character.TakeHit(new HitData(40f, hit.point, ray.direction, hit.collider));
                }
                
                Vector3 scarePoint = hit.point; // scare point should be position of a gun that made that shot
                foreach (NonPlayableCharacter npc in npcManager.GetAllInstances())
                {
                    npc.Scare(scarePoint);
                }
                Debug.Log($"Scared all NPCs on {scarePoint}");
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