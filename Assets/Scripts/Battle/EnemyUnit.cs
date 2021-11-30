using RPG2D.Enemy;
using RPG2D.AI;
using UnityEngine;

namespace RPG2D.Battle
{
    public class EnemyUnit : BattleUnit
    {
        public int EXP { get; private set; }
        public int Gil { get; private set; }

        public override void Attack(BattleUnit target)
        {
            base.Attack(target);

            // training related stuff
            EnemyAgent enemyAgent = FindObjectOfType<EnemyAgent>();
            if (target == null || target.CurrentHP <= 0)
            {
                enemyAgent.AddReward(-1f);
            }
            else
            {
                int targetDefense = target.IsDefending ? Mathf.FloorToInt(target.Stats.Defense * 1.5f) : target.Stats.Defense;
                int damage = Mathf.FloorToInt(Stats.Attack * (100f / (100 + targetDefense)));

                enemyAgent.AddReward(EnemyActionEvaluator.GetReward(target as PlayerUnit, damage));
                BattleDataRecorder.CumulativeDamageTaken += damage;
            }
        }

        public override void Defend()
        {
            base.Defend();

            FindObjectOfType<EnemyAgent>().AddReward(EnemyActionEvaluator.GetReward());
        }

        public void SetupEnemyUnit(EnemyObject enemyObject)
        {
            unitName = enemyObject.EnemyName;
            stats = enemyObject.Stats;
            CurrentHP = Stats.HP;
            CurrentMP = Stats.MP;
            EXP = enemyObject.EXP;
            Gil = enemyObject.Gil;
        }

        protected override void HandleBattleUnitDeath()
        {
            BattleSystem.Instance.RemoveBattleUnit(this);
            Destroy(gameObject, 1f);
        }
    }
}