namespace RPG2D.Battle
{
    public class EnemyUnitSelectionButtonGenerator : BattleUnitSelectionButtonGenerator
    {
        protected override void AssignAliveBattleUnits()
        {
            battleUnits = FindObjectsOfType<EnemyUnit>();
        }

        protected override void GenerateSkillTargetSelectionButtons(BattleUnit initiator, SkillDataObject skillData)
        {
            if (skillData.SkillType != SkillType.WhiteMagic)
            {
                base.GenerateSkillTargetSelectionButtons(initiator, skillData);
            }
        }

        private void OnEnable()
        {
            BattleEvent.OnAttackButtonPressed += GenerateAttackTargetSelectionButtons;
            BattleEvent.OnSkillTargetSelection += GenerateSkillTargetSelectionButtons;
        }

        private void OnDisable()
        {
            BattleEvent.OnAttackButtonPressed -= GenerateAttackTargetSelectionButtons;
            BattleEvent.OnSkillTargetSelection -= GenerateSkillTargetSelectionButtons;
        }
    }
}