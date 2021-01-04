using UnityEngine;
using System.Collections;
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
            playerUnits = FindObjectsOfType<PlayerUnit>();
            enemyUnits = FindObjectsOfType<EnemyUnit>();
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
                BattleEventManager.Instance.BattleState = BattleState.PlayerTurn;
            }
            else
            {
                BattleEventManager.Instance.BattleState = BattleState.EnemyTurn;
            }
        }

        private void StartBattleLoop()
        {
            BattleState startingState = BattleEventManager.Instance.BattleState;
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
            throw new System.NotImplementedException();
        }

        private void EnemyTurn()
        {
            foreach (var enemyUnit in enemyUnits)
            {
                
            }

            if (playerUnits.Length > 0)
            {
                BattleEventManager.Instance.BattleState = BattleState.PlayerTurn;
            }
            else
            {
                BattleEventManager.Instance.BattleState = BattleState.Lost;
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

                if (enemyUnits.Length > 0)
                {
                    BattleEventManager.Instance.BattleState = BattleState.EnemyTurn;
                }
                else
                {
                    BattleEventManager.Instance.BattleState = BattleState.Won;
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

        private void OnEnable()
        {
            BattleEvent.OnBattleInitiated += DetermineFirstTurn;
            BattleEvent.OnBattleLoopStarted += StartBattleLoop;
        }

        private void OnDisable()
        {
            BattleEvent.OnBattleInitiated -= DetermineFirstTurn;
            BattleEvent.OnBattleLoopStarted -= StartBattleLoop;
        }
    }
}