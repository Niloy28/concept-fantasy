using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG2D.Battle
{
    public class PlayerCommandManager : MonoBehaviour
    {
        private BattleCommand currentPlayerCommand;

        public Queue<BattleCommand> PlayerCommands { get; set; } = new Queue<BattleCommand>();
        public static PlayerCommandManager Instance { get; private set; }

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
            while (PlayerCommands.Count != 0)
            {
                if (currentPlayerCommand == null || currentPlayerCommand.IsFinished)
                {
                    currentPlayerCommand = PlayerCommands.Dequeue();
                    currentPlayerCommand.Execute();
                    yield return new WaitForSeconds(currentPlayerCommand.CommandDelay);
                    currentPlayerCommand.MarkAsFinished();
                }
            }
        }

        private void AssignDefendingAction(PlayerUnit playerUnit)
        {
            DefendCommand defendCommand = new DefendCommand(playerUnit);

            PlayerCommands.Enqueue(defendCommand);
            StartCoroutine(BattleSystem.Instance.GoToNextCharacterActions());
        }

        private void OnEnable()
        {
            BattleEvent.OnDefendButtonPressed += AssignDefendingAction;
        }

        private void OnDisable()
        {
            BattleEvent.OnDefendButtonPressed -= AssignDefendingAction;
        }
    }
}