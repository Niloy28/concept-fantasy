using Newtonsoft.Json;
using RPG2D.Battle;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RPG2D.AI
{
    public static class EnemyActionEvaluator
    {
        private static PlayerPerformance playerPerformance;
        private static PlayerPerformanceWeights performanceWeights;
        private static readonly int meanTurnToKO;

        static EnemyActionEvaluator()
        {
            string performanceDataPath = Path.Combine(Application.dataPath, @"game_data\performance.json");
            string weightPath = Path.Combine(Application.dataPath, @"game_data\difficulty.json");
            string turnPath = Path.Combine(Application.dataPath, @"game_data\meanTurn.json");

            using (StreamReader r = new StreamReader(performanceDataPath))
            {
                string performanceJson = r.ReadToEnd();
                playerPerformance = JsonConvert.DeserializeObject<PlayerPerformance>(performanceJson);
            }

            using (StreamReader r = new StreamReader(weightPath))
            {
                string weightJson = r.ReadToEnd();
                var weightDict = JsonConvert.DeserializeObject<Dictionary<GameDifficulty, PlayerPerformanceWeights>>(weightJson);
                performanceWeights = weightDict[BattleManager.Instance.GameDifficulty];
            }

            using (StreamReader r = new StreamReader(turnPath))
            {
                string turnJson = r.ReadToEnd();
                var meanTurnDict = JsonConvert.DeserializeObject<Dictionary<GameDifficulty, int>>(turnJson);
                meanTurnToKO = meanTurnDict[BattleManager.Instance.GameDifficulty];
            }
        }

        public static float GetRewardForDamagingPlayer(EnemyUnit enemy, int damageByEnemy)
        {
            return ((float)damageByEnemy / (enemy.Stats.HP)) + Multiply(performanceWeights, playerPerformance);
        }

        public static float GetRewardForEnemyDamaged(PlayerUnit player, int damageDealtToEnemy)
        {
            return -((float)damageDealtToEnemy / (player.Stats.HP)) + Multiply(performanceWeights, playerPerformance);
        }

        public static float GetRewardForEnemyDefend()
        {
            return -0.5f - Multiply(performanceWeights, playerPerformance);
        }

        public static float GetRewardForEnemyKO()
        {
            return Multiply(performanceWeights, playerPerformance) + ((BattleManager.Instance.BattleTurn - meanTurnToKO) / meanTurnToKO);
        }

        public static float GetRewardForPlayerKO()
        {
            return Multiply(performanceWeights, playerPerformance) - ((BattleManager.Instance.BattleTurn - meanTurnToKO) / meanTurnToKO);
        }

        public static void WriteNewData(bool hasPlayerWon)
        {
            if (hasPlayerWon)
            {
                playerPerformance.Wins++;
            }
            else
            {
                playerPerformance.Losses++;
            }
            playerPerformance.Total++;
            playerPerformance.AvgMaxHealth = BattleDataRecorder.AvgMaxHealth;
            playerPerformance.NormalizedDamageDealt = BattleDataRecorder.NormalizedDamageDealt;
            playerPerformance.NormalizedDamageTaken = BattleDataRecorder.NormalizedDamageTaken;

            string newPerformance = JsonUtility.ToJson(playerPerformance);
            string performancePath = Path.Combine(Application.dataPath, @"game_data\performance.json");
            File.WriteAllText(performancePath, newPerformance);

            if (BattleManager.Instance.IsTraining && playerPerformance.Total == 20)
            {
                UnityEditor.EditorApplication.isPlaying = false;
            }
        }

        private static float Multiply(PlayerPerformanceWeights performanceWeights, PlayerPerformance playerPerformance)
        {
            float result = 0f;

            result += (playerPerformance.Wins / Mathf.Max(playerPerformance.Total, 1)) * performanceWeights.winW;
            result += (playerPerformance.Losses / Mathf.Max(playerPerformance.Total, 1)) * performanceWeights.lossW;
            result += playerPerformance.AvgMaxHealth * performanceWeights.maxHealthW;
            result += playerPerformance.NormalizedDamageDealt * performanceWeights.normalizedDamageDealtW;
            result += playerPerformance.NormalizedDamageTaken * performanceWeights.normalizedDamageTakenW;

            return result;
        }
    }
}