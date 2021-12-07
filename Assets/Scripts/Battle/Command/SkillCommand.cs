namespace RPG2D.Battle
{
    public class SkillCommand : BattleCommand
    {
        private readonly BattleUnit initiator;
        private readonly BattleUnit target;
        private readonly SkillDataObject skillData;
        private bool isFinished;

        public override float CommandDelay => 1f;

        public override bool IsFinished => isFinished;

        public SkillCommand(BattleUnit initiator, BattleUnit target, SkillDataObject skillData)
        {
            this.initiator = initiator;
            this.target = target;
            this.skillData = skillData;
        }

        public override void Execute()
        {
            initiator.UseSkill(target, skillData);
        }

        public override void MarkAsFinished()
        {
            isFinished = true;
        }
    }
}