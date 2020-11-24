using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace RPG2D.Battle
{
    public class BattleSystem : MonoBehaviour
    {
        [SerializeField] private GameObject actionMenuPrefab;
        [SerializeField] private Canvas battleUI;

        private EnemyUnit[] enemyUnits;
        private PlayerUnit[] playerUnits;

        private BattleState battleState;

        private void Start()
        {
            playerUnits = FindObjectsOfType<PlayerUnit>();
            enemyUnits = FindObjectsOfType<EnemyUnit>();

            DetermineFirstTurn();
            BattleLoop();
        }

        private void DetermineFirstTurn()
        {
            int enemySpeedTotal = 0;
            int playerSpeedTotal = 0;

            foreach (var enemyUnit in enemyUnits)
            {
                enemySpeedTotal += enemyUnit.Stats.Speed;
            }
            foreach (var playerUnit in playerUnits)
            {
                playerSpeedTotal += playerUnit.Stats.Speed;
            }

            int playerSpeedAdvantage = playerSpeedTotal - enemySpeedTotal;
            int randNum = Random.Range(playerSpeedAdvantage, playerSpeedTotal);
            if (randNum >= Random.Range(playerSpeedAdvantage, enemySpeedTotal))
            {
                battleState = BattleState.PlayerTurn;
            }
            else
            {
                battleState = BattleState.EnemyTurn;
            }
        }

        private void BattleLoop()
        {
            if (battleState == BattleState.PlayerTurn)
            {
                PlayerTurn();
            }
            else if (battleState == BattleState.EnemyTurn)
            {
                EnemyTurn();
            }
            else
            {
                HandleBattleEnd();
            }
        }

        private void HandleBattleEnd()
        {
            throw new System.NotImplementedException();
        }

        private void EnemyTurn()
        {
            //throw new System.NotImplementedException();
        }

        private void PlayerTurn()
        {
            List<PlayerUnit> orderedCharacters = playerUnits.OrderBy(playerUnit => playerUnit.Stats.Speed).ToList();

            foreach (var character in orderedCharacters)
            {
                var actionMenu = Instantiate(actionMenuPrefab, battleUI.transform);

                actionMenu.GetComponent<ActionMenu>().PopulateActionMenu(character);
            }
        }
    }
}