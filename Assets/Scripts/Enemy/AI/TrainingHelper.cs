using RPG2D.Battle;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D.AI
{
    public class TrainingHelper : MonoBehaviour
    {
        private static bool isFirstRun = true;

        public static void ResetBattleScene()
        {
            if (isFirstRun)
            {
                isFirstRun = false;
                return;
            }

            SceneManager.LoadScene("Battle");
            isFirstRun = true; // agent calls OnEpisodeBegin twice so this is required
        }

        internal static void AutomatePlayerActions(List<PlayerUnit> playerUnits, List<EnemyUnit> enemyUnits, int enemyCount)
        {
            foreach (var playerUnit in playerUnits)
            {
                int playerAction = Random.Range(0, 2);

                BattleCommand battleCommand;
                if (playerAction == 0)
                {
                    int target = Random.Range(0, enemyCount);
                    battleCommand = new AttackCommand(playerUnit, enemyUnits[target]);
                }
                else
                {
                    battleCommand = new DefendCommand(playerUnit);
                }
                PlayerCommandManager.Instance.PlayerCommands.Enqueue(battleCommand);
            }
        }
    }
}