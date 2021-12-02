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

        static EnemyActionEvaluator()
        {
            string performanceDataPath = Path.Combine(Application.dataPath, @"game_data\performance.json");
            string weightPath = Path.Combine(Application.dataPath, @"game_data\difficulty.json");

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
        }

        public static float GetReward(PlayerUnit playerUnit, int damageByEnemy)
        {
            // reward for attacking
            return ((float)damageByEnemy / Mathf.Max(playerUnit.CurrentHP, 1)) + Multiply(performanceWeights, playerPerformance);
        }

        public static float GetReward()
        {
            // reward for defending
            return -0.05f - Multiply(performanceWeights, playerPerformance);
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

            if (playerPerformance.Total == 20)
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