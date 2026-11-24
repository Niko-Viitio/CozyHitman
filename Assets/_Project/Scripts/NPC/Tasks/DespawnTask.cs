namespace NPC
{
    public class DespawnTask : Task
    {
        public override bool CanBeCompleted(NonPlayableCharacter character) => true;

        public override string ToString()
        {
            return $"<DespawnTask>";
        }
    }
}