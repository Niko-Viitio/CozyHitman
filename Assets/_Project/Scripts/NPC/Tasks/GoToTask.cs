// Used by BehaviorManager to switch current task to given TaskIndex.

namespace NPC
{
    public class GoToTask : Task
    {
        public readonly int TaskIndexDelta;

        public override bool CanBeCompleted(NonPlayableCharacter character)
        {
            return true;
        }
        
        public GoToTask(int taskIndexDelta)
        {
            TaskIndexDelta = taskIndexDelta;
        }

        public override string ToString()
        {
            return $"<GoToTask({TaskIndexDelta})>";
        }
    }
}