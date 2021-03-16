namespace RPG2D.Battle
{
    public abstract class BattleCommand
    {
        public abstract float CommandDelay { get; }
        public abstract bool IsFinished { get; }

        public abstract void Execute();

        public abstract void MarkAsFinished();
    }
}