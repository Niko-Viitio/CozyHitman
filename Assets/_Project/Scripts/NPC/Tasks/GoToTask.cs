// Used by BehaviorManager to switch current task to given TaskIndex.

namespace NPC
{
    public class GoToTask : Task
    {
        public readonly int TaskIndex;

        public override bool CanBeCompleted(NonPlayableCharacter character)
        {
            return true;
        }
        
        public GoToTask(int taskIndex)
        {
            TaskIndex = taskIndex;
        }

        public override string ToString()
        {
            return $"<GoToTask({TaskIndex})>";
        }
    }
}