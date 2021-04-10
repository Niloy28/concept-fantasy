using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RPG2D.AI;

namespace RPG2D.Battle
{
    public class BattleSystem : MonoBehaviour
    {
        [SerializeField] private GameObject actionMenuPrefab;
        [SerializeField] private Canvas battleUI;

        private BattleState battleState;
        private List<EnemyUnit> enemyUnits;
        private List<PlayerUnit> playerUnits;
        private Queue<PlayerUnit> orderedPlayerUnits;

        public static BattleSystem Instance { get; private set; }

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
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            DetermineFirstTurn();
            StartBattleLoop();
        }

        private void DetermineFirstTurn()
        {
            int enemySpeedTotal = 0;
            int playerSpeedTotal = 0;

            GetAliveBattleUnits();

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

        private void GetAliveBattleUnits()
        {
            playerUnits = FindObjectsOfType<PlayerUnit>().Where(playerUnit => playerUnit.CurrentHP > 0).ToList();
            enemyUnits = FindObjectsOfType<EnemyUnit>().ToList();
        }

        private void StartBattleLoop()
        {
            BattleState startingState = battleState;

            GetAliveBattleUnits();
            orderedPlayerUnits = new Queue<PlayerUnit>(playerUnits.Where(playerUnit => playerUnit.CurrentHP > 0).OrderBy(playerUnit => playerUnit.Stats.Speed));

            if (startingState == BattleState.PlayerTurn)
            {
                PlayerTurn();
            }
            else if (startingState == BattleState.EnemyTurn)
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
            if (battleState == BattleState.Won)
            {
                Debug.Log("yippee the player won");
            }
            else if (battleState == BattleState.Lost)
            {
                Debug.Log("boohoo the player lost");
            }
        }

        private void EnemyTurn()
        {
            foreach (var enemyUnit in enemyUnits)
            {
                EnemyAgent enemyAgent = enemyUnit.GetComponentInChildren<EnemyAgent>();
                enemyAgent.RequestDecision();
            }
            StartCoroutine(ExecuteEnemyCommands());

        }

        private IEnumerator ExecuteEnemyCommands()
        {
            yield return new WaitForSecondsRealtime(2f);
            yield return StartCoroutine(EnemyCommandManager.Instance.ExecuteCommands());

            if (playerUnits.Count > 0)
            {
                battleState = BattleState.PlayerTurn;
            }
            else
            {
                battleState = BattleState.Lost;
            }
            StartBattleLoop();
        }

        private void PlayerTurn()
        {
            StartCoroutine(GoToNextCharacterActions());
        }

        public IEnumerator GoToNextCharacterActions()
        {
            ClearOldButtons();

            if (orderedPlayerUnits.Count != 0)
            {
                var playerUnit = orderedPlayerUnits.Dequeue();
                var actionMenuGO = Instantiate(actionMenuPrefab, battleUI.transform);

                ActionMenu actionMenu = actionMenuGO.GetComponent<ActionMenu>();
                actionMenu.SetupActionMenuButtons(playerUnit);
            }
            else
            {
                yield return StartCoroutine(PlayerCommandManager.Instance.ExecuteCommands());

                if (enemyUnits.Count > 0)
                {
                    battleState = BattleState.EnemyTurn;
                }
                else
                {
                    battleState = BattleState.Won;
                }
                StartBattleLoop();
            }
        }

        private void ClearOldButtons()
        {
            foreach (var item in FindObjectsOfType<ActionMenu>())
            {
                Destroy(item.gameObject);
            }
            foreach (var item in FindObjectsOfType<BattleSelectionButton>())
            {
                Destroy(item.gameObject);
            }
        }

        public void RemoveBattleUnit(BattleUnit battleUnit)
        {
            if (battleUnit is EnemyUnit)
            {
                enemyUnits.Remove(battleUnit as EnemyUnit);
            }
            else if (battleUnit is PlayerUnit)
            {
                playerUnits.Remove(battleUnit as PlayerUnit);
                battleUnit.GetComponent<SpriteRenderer>().color = Color.black;
            }

            CheckBattleEnd();
        }

        private void CheckBattleEnd()
        {
            if (enemyUnits.Count == 0)
            {
                battleState = BattleState.Won;
            }
            else if (playerUnits.Count == 0)
            {
                battleState = BattleState.Lost;
            }
            HandleBattleEnd();
        }

        private void OnEnable()
        {
            BattleEvent.OnBattleUnitDown += RemoveBattleUnit;
        }

        private void OnDisable()
        {
            BattleEvent.OnBattleUnitDown -= RemoveBattleUnit;
        }
    }
}