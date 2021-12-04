namespace RPG2D.Battle
{
    public class AttackCommand : BattleCommand
    {
        private readonly BattleUnit initiator;
        private readonly BattleUnit target;

        private bool isFinished;

        public override float CommandDelay => 1f;
        public override bool IsFinished => isFinished;

        public AttackCommand(BattleUnit initiator, BattleUnit target)
        {
            this.initiator = initiator;
            this.target = target;
        }

        public override void Execute()
        {
            initiator.Attack(target);
        }

        public override void MarkAsFinished()
        {
            isFinished = true;
        }
    }
}