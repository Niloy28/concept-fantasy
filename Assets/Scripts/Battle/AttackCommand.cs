namespace RPG2D.Battle
{
    public class AttackCommand : BattleCommand
    {
        private readonly BattleUnit initiator;
        private readonly BattleUnit target;

        private bool isFinished;

        public override float CommandDelay { get; } = 1f;

        public AttackCommand(BattleUnit initiator, BattleUnit target)
        {
            this.initiator = initiator;
            this.target = target;
        }

        public override bool IsFinished => isFinished;

        public override void Execute()
        {
            initiator.Attack(target);

            isFinished = true;
        }

        public override void MarkAsFinished()
        {
            isFinished = true;
        }
    }
}