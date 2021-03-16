using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG2D.Battle
{
    public class EnemyCommandManager : MonoBehaviour
    {
        private BattleCommand currentEnemyCommand;

        public Queue<BattleCommand> EnemyCommands { get; set; } = new Queue<BattleCommand>();
        public static EnemyCommandManager Instance { get; private set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        public IEnumerator ExecuteCommands()
        {
            while (EnemyCommands.Count != 0)
            {
                if (currentEnemyCommand == null || currentEnemyCommand.IsFinished)
                {
                    currentEnemyCommand = EnemyCommands.Dequeue();
                    currentEnemyCommand.Execute();
                    yield return new WaitForSecondsRealtime(currentEnemyCommand.CommandDelay);
                    currentEnemyCommand.MarkAsFinished();
                }
            }
        }
    }
}