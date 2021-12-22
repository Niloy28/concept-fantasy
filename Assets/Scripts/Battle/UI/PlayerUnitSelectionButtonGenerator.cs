using System.Linq;

namespace RPG2D.Battle
{
    public class PlayerUnitSelectionButtonGenerator : BattleUnitSelectionButtonGenerator
    {
        protected override void AssignAliveBattleUnits()
        {
            battleUnits = FindObjectsOfType<PlayerUnit>().Where(playerUnit => playerUnit.CurrentHP > 0).ToList<BattleUnit>();
            battleUnits.Reverse();
        }

        protected override void GenerateSkillTargetSelectionButtons(BattleUnit initiator, SkillDataObject skillData)
        {
            if (skillData.SkillType == SkillType.WhiteMagic)
            {
                base.GenerateSkillTargetSelectionButtons(initiator, skillData);
            }
        }

        private void OnEnable()
        {
            BattleEvent.OnSkillTargetSelection += GenerateSkillTargetSelectionButtons;
        }

        private void OnDisable()
        {
            BattleEvent.OnSkillTargetSelection -= GenerateSkillTargetSelectionButtons;
        }
    }
}