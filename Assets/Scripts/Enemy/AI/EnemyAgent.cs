using RPG2D.Battle;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace RPG2D.AI
{
    public class EnemyAgent : Agent
    {
        private List<PlayerUnit> playerUnits;
        private EnemyUnit enemyUnitComp;

        public override void Initialize()
        {
            GetAlivePlayerUnits();
        }

        private void GetAlivePlayerUnits()
        {
            playerUnits = FindObjectsOfType<PlayerUnit>().Where(playerUnit => playerUnit.CurrentHP > 0).ToList();
        }

        public override void OnEpisodeBegin()
        {
            enemyUnitComp = GetComponentInParent<EnemyUnit>();
            Reset();
        }

        private void Reset()
        {
            Debug.Log("Agent Started.");
        }

        public override void CollectObservations(VectorSensor sensor)
        {
            foreach (var unit in playerUnits)
            {
                sensor.AddObservation(unit.CurrentHP);
                sensor.AddObservation(unit.CurrentMP);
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

        public override void Heuristic(float[] actionsOut)
        {

        }
    }
}