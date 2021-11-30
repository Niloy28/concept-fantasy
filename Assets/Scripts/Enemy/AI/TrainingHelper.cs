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

            SceneManager.LoadScene("Battle", LoadSceneMode.Additive);
            isFirstRun = true; // agent calls OnEpisodeBegin twice so this is required
        }

        public static void AutomatePlayerActions(List<PlayerUnit> playerUnits, List<EnemyUnit> enemyUnits, int enemyCount)
        {
            foreach (var playerUnit in playerUnits)
            {
                // let's assume player will attack 7/8 times
                int playerAction = Random.Range(0, 8);

                BattleCommand battleCommand;
                if (playerAction < 7)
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