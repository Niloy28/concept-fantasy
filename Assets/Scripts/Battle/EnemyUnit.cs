using RPG2D.Enemy;

namespace RPG2D.Battle
{
    public class EnemyUnit : BattleUnit
    {
        public void SetupEnemyUnit(EnemyObject enemyObject)
        {
            unitName = enemyObject.EnemyName;
            stats = enemyObject.Stats;
            CurrentHP = Stats.HP;
            CurrentMP = Stats.MP;
        }
    }
}