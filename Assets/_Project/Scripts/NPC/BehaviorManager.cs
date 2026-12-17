using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace NPC
{
    public class BehaviorManager
    {
        public enum EmotionalState { Normal, Scared }
        
        private List<Task> tasks = new();
        private int currentTaskIndex;
        private EmotionalState emotionalState;
        private Persona persona;
        public bool IsChasing;

        public BehaviorManager(NonPlayableCharacter character, Persona persona)
        {
            this.persona = persona;
        }
        
        public BehaviorManager(NonPlayableCharacter character, Persona persona, IEnumerable<Task> predefinedTasks) : this(character, persona)
        {
            AddTasks(predefinedTasks);
        }

        [CanBeNull]
        public Task GetCurrentTask()
        {
            return currentTaskIndex < tasks.Count ? tasks[currentTaskIndex] : null;
        }

        public List<Task> GetTasks()
        {
            return new List<Task>(tasks);
        }

        public bool TryStartNextTask(NonPlayableCharacter character, bool force = false)
        {
            Task currentTask = GetCurrentTask();
            if (currentTask == null) return false;
            if (!currentTask.CanBeCompleted(character)) return false;
            if (currentTask is GoToTask goToTask)
            {
                currentTaskIndex += goToTask.TaskIndexDelta;
            }
            else
            {
                currentTaskIndex++;
            }
            return true;
        }

        public void ClearTasks()
        {
            tasks.Clear();
            currentTaskIndex = 0;
        }

        public void AddTask(Task task)
        {
            tasks.Add(task);
        }

        public void AddTasks(IEnumerable<Task> tasks)
        {
            foreach (Task task in tasks) AddTask(task);
        }
        
        public void Scare(Vector3 scarePoint, float distanceToGetAway)
        {
            ClearTasks();
            AddTask(new EvadePointTask(scarePoint, distanceToGetAway));
            emotionalState = EmotionalState.Scared;
        }
        
        public void Scare(Transform scareObjectTransform, float distanceToGetAway)
        {
            ClearTasks();
            AddTask(new EvadeObjectTask(scareObjectTransform, distanceToGetAway));
            emotionalState = EmotionalState.Scared;
        }

        public void ResetEmotionalState()
        {
            emotionalState = EmotionalState.Normal;
        }

        public EmotionalState GetEmotionalState() => emotionalState;

        public static Task[] GenerateTasks(int amount = 5, bool loopAtTheEnd = false)
        {
            Task[] generatedTasks = new Task[amount+(loopAtTheEnd?1:0)];
            List<PointOfInterest> possiblePoints = Object.FindObjectsByType<PointOfInterest>(FindObjectsSortMode.None).ToList();
            for (int i = 0; i < amount; i++)
            {
                PointOfInterest point = possiblePoints[Random.Range(0, possiblePoints.Count)];
                generatedTasks[i] = new MoveTask(point);
            }
            if (loopAtTheEnd) generatedTasks[amount] = new GoToTask(-amount);
            return generatedTasks;
        }
    }
}