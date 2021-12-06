namespace RPG2D.Battle
{
    public class MagicCommand : BattleCommand
    {
        public override float CommandDelay => 1f;

        public override bool IsFinished => isFinished;

        private bool isFinished;
        private readonly BattleUnit initiator;
        private readonly BattleUnit target;
        private readonly MagicDataObject magicData;

        public MagicCommand(BattleUnit initiator, BattleUnit target, MagicDataObject magicData)
        {
            this.initiator = initiator;
            this.target = target;
            this.magicData = magicData;
        }

        public override void Execute()
        {
            initiator.Magic(target, magicData);
        }

        public override void MarkAsFinished()
        {
            isFinished = true;
        }
    }
}