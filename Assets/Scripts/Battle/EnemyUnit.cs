using RPG2D.Enemy;
using RPG2D.AI;
using UnityEngine;

namespace RPG2D.Battle
{
    public class EnemyUnit : BattleUnit
    {
        public int EXP { get; private set; }
        public int Gil { get; private set; }

        private EnemyAgent enemyAgent;

        private void Awake()
        {
            enemyAgent = FindObjectOfType<EnemyAgent>();
        }

        public override void Attack(BattleUnit target)
        {
            base.Attack(target);

            // training related stuff
            if (target == null || target.CurrentHP <= 0)
            {
                // reward when a player unit is KO'd
                enemyAgent.AddReward(EnemyActionEvaluator.GetRewardForPlayerKO());
            }
            else
            {
                int targetDefense = target.IsDefending ? Mathf.FloorToInt(target.Stats.Defense * 1.5f) : target.Stats.Defense;
                int damage = Mathf.FloorToInt(Stats.Attack * (100f / (100 + targetDefense)));

                // reward when enemy damages a player unit
                enemyAgent.AddReward(EnemyActionEvaluator.GetRewardForDamagingPlayer(this, damage));
                BattleDataRecorder.CumulativeDamageTaken += damage;
            }
        }

        public override void Defend()
        {
            base.Defend();

            // reward when enemy defends
            enemyAgent.AddReward(EnemyActionEvaluator.GetRewardForEnemyDefend());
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