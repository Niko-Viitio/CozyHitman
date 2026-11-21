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

        [CanBeNull]
        public Task GetCurrentTask()
        {
            return currentTaskIndex < tasks.Count ? tasks[currentTaskIndex] : null;
        }

        public bool TryStartNextTask(NonPlayableCharacter character, bool force = false)
        {
            Task currentTask = GetCurrentTask();
            if (currentTask == null) return false;
            if (!currentTask.CanBeCompleted(character)) return false;
            if (currentTask is GoToTask goToTask)
            {
                currentTaskIndex = goToTask.TaskIndex;
            }
            else
            {
                currentTaskIndex++;
            }
            return true;
        }
        
        public BehaviorManager(NonPlayableCharacter character, List<Task> _tasks)
        {
            tasks.AddRange(_tasks);
        }
        
        public BehaviorManager(NonPlayableCharacter character, int generatedTasksAmount, bool loop = false)
        {
            List<PointOfInterest> possiblePoints = Object.FindObjectsByType<PointOfInterest>(FindObjectsSortMode.None).ToList();
            for (int i = 0; i < generatedTasksAmount; i++)
            {
                PointOfInterest point = possiblePoints[Random.Range(0, possiblePoints.Count)];
                tasks.Add(new MoveTask(point.GetPoint(), point.GetRadius()));
            }
            if (loop) tasks.Add(new GoToTask(0));
        }
    }
}