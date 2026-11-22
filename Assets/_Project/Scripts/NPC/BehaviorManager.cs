using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace NPC
{
    public class BehaviorManager
    {
        private List<Task> tasks = new();
        private int currentTaskIndex;
        
        public BehaviorManager(NonPlayableCharacter character, List<Task> _tasks)
        {
            foreach (Task task in _tasks) AddTask(task);
        }
        
        public BehaviorManager(NonPlayableCharacter character, int generatedTasksAmount, bool loop = false)
        {
            List<PointOfInterest> possiblePoints = Object.FindObjectsByType<PointOfInterest>(FindObjectsSortMode.None).ToList();
            for (int i = 0; i < generatedTasksAmount; i++)
            {
                PointOfInterest point = possiblePoints[Random.Range(0, possiblePoints.Count)];
                AddTask(new MoveTask(point));
            }
            if (loop) AddTask(new GoToTask(-generatedTasksAmount));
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

        private void ClearTasks()
        {
            tasks.Clear();
            currentTaskIndex = 0;
        }

        private void AddTask(Task task)
        {
            tasks.Add(task);
        }
        
        public void Scare(Vector3 scarePoint, float distanceToGetAway)
        {
            ClearTasks();
            AddTask(new EvadePointTask(scarePoint, distanceToGetAway));
        }
        
        public void Scare(GameObject scareObject, float distanceToGetAway)
        {
            ClearTasks();
            AddTask(new EvadeObjectTask(scareObject.transform, distanceToGetAway));
        }
        
        public void Scare(Transform scareObjectTransform, float distanceToGetAway)
        {
            ClearTasks();
            AddTask(new EvadeObjectTask(scareObjectTransform, distanceToGetAway));
        }
    }
}