namespace RPG2D.Battle
{
    public class EnemyUnitSelectionButtonGenerator : BattleUnitSelectionButtonGenerator
    {
        protected override void AssignAliveBattleUnits()
        {
            battleUnits = FindObjectsOfType<EnemyUnit>();
        }

        private void OnEnable()
        {
            BattleEvent.OnAttackButtonPressed += GenerateSelectionButtons;
        }

        private void OnDisable()
        {
            BattleEvent.OnAttackButtonPressed -= GenerateSelectionButtons;
        }
    }
}