using Newtonsoft.Json;
using RPG2D.Battle;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Unity.MLAgents;

namespace RPG2D.AI
{
    public static class EnemyActionEvaluator
    {
        private static PlayerPerformance playerPerformance;
        private static PlayerPerformanceWeights performanceWeights;
        private static readonly int meanTurnToKO;
        private static StatsRecorder statsRecorder;

        static EnemyActionEvaluator()
        {
            string performanceDataPath = Path.Combine(Application.dataPath, @"game_data\performance.json");
            string weightPath = Path.Combine(Application.dataPath, @"game_data\difficulty.json");
            string turnPath = Path.Combine(Application.dataPath, @"game_data\meanTurn.json");
            statsRecorder = Academy.Instance.StatsRecorder;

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
            return ((float)damageByEnemy / (enemy.Stats.HP)) * Multiply(performanceWeights, playerPerformance);
        }

        public static float GetRewardForEnemyDamaged(PlayerUnit player, int damageDealtToEnemy)
        {
            return -((float)damageDealtToEnemy / (player.Stats.HP)) * Multiply(performanceWeights, playerPerformance);
        }

        public static float GetRewardForEnemyDefend()
        {
            return Mathf.Clamp(-5f * Multiply(performanceWeights, playerPerformance), -0.8f, 0.2f);
        }

        public static float GetRewardForEnemyKO()
        {
            return Multiply(performanceWeights, playerPerformance) * ((BattleManager.Instance.BattleTurn - meanTurnToKO) / meanTurnToKO);
        }

        public static float GetRewardForPlayerKO()
        {
            return -Multiply(performanceWeights, playerPerformance) * ((BattleManager.Instance.BattleTurn - meanTurnToKO) / meanTurnToKO);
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

            string newPeformanceJson = JsonUtility.ToJson(playerPerformance);
            string performanceJsonPath = Path.Combine(Application.dataPath, @"game_data\performance.json");
            File.WriteAllText(performanceJsonPath, newPeformanceJson);

            // generate csv data
            string performanceCsv = string.Format("{0},{1},{2}\n", playerPerformance.Total, playerPerformance.NormalizedDamageDealt, playerPerformance.NormalizedDamageTaken);
            string performanceCsvPath = Path.Combine(Application.dataPath, @"game_data\performanceData.csv");
            File.AppendAllText(performanceCsvPath, performanceCsv);

            // add performance data to tensorboard
            statsRecorder.Add("NormalizedDamageToEnemy", playerPerformance.NormalizedDamageDealt);
            statsRecorder.Add("NormalizedDamageFromEnemy", playerPerformance.NormalizedDamageTaken);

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