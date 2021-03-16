namespace RPG2D.Battle
{
    public class DefendCommand : BattleCommand
    {
        private readonly BattleUnit initiator;
        private bool isFinished;

        public override float CommandDelay { get; } = 1f;
        public override bool IsFinished => isFinished;

        public DefendCommand(BattleUnit initiator)
        {
            this.initiator = initiator;
        }

        public override void Execute()
        {
            initiator.Defend();
        }

        public override void MarkAsFinished()
        {
            isFinished = true;
        }
    }
}