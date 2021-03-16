using UnityEngine;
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

        protected override void HandleBattleUnitDeath()
        {
            BattleSystem.Instance.RemoveBattleUnit(this);
            Destroy(gameObject, 1f);
        }
    }
}