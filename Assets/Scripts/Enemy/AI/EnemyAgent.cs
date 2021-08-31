using RPG2D.Battle;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using Unity.Barracuda;

namespace RPG2D.AI
{
    public class EnemyAgent : Agent
    {
        private List<PlayerUnit> playerUnits;
        private EnemyUnit enemyUnitComp;

        public override void Initialize()
        {
            string behaviorName = "EnemyAgent";
            NNModel model = Resources.Load<NNModel>("model/EnemyAgent");
            SetModel(behaviorName, model);
        }

        public override void OnEpisodeBegin()
        {
            base.OnEpisodeBegin();

            TrainingHelper.ResetBattleScene();
        }

        private void GetPlayerUnits()
        {
            playerUnits = FindObjectsOfType<PlayerUnit>().ToList();
        }

        public override void CollectObservations(VectorSensor sensor)
        {
            sensor.AddObservation(enemyUnitComp.CurrentHP);
            sensor.AddObservation(enemyUnitComp.Stats.Attack);

            GetPlayerUnits();
            foreach (var unit in playerUnits)
            {
                sensor.AddObservation(unit.CurrentHP);
                sensor.AddObservation(unit.Stats.Attack);
                sensor.AddObservation(unit.Stats.Defense);
            }
        }

        public override void OnActionReceived(float[] vectorAction)
        {
            int[] discreteAction = new int[vectorAction.Length];

            for (int i = 0; i < vectorAction.Length; i++)
            {
                discreteAction[i] = Mathf.RoundToInt(vectorAction[i]);
            }

            int action = discreteAction[0];
            int playerUnitIndex = discreteAction[1];
            BattleCommand battleCommand;

            if (action == 0)
            {
                PlayerUnit target = playerUnits[playerUnitIndex];
                battleCommand = new AttackCommand(enemyUnitComp, target);
            }
            else
            {
                battleCommand = new DefendCommand(enemyUnitComp);
            }
            EnemyCommandManager.Instance.EnemyCommands.Enqueue(battleCommand);
        }

        public void FeedEnemyUnitToBrain(EnemyUnit enemyUnit)
        {
            enemyUnitComp = enemyUnit;
        }
    }
}