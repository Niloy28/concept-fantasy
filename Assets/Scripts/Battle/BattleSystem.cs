using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RPG2D.AI;

namespace RPG2D.Battle
{
    public class BattleSystem : MonoBehaviour
    {
        // for training only
        [Header("Training")]
        [SerializeField] private GameDifficulty gameDifficulty;

        [Header("Prefab")]
        [SerializeField] private GameObject actionMenuPrefab;
        [SerializeField] private Canvas battleUI;

        private BattleState battleState;

        // maintain all lists of units in the battle
        private List<EnemyUnit> enemyUnits;
        private List<PlayerUnit> playerUnits;
        private List<PlayerUnit> deadPlayerUnits;
        private Queue<PlayerUnit> orderedPlayerUnits;

        private EnemyAgent enemyBrain;
        private bool hasBattleStarted;

        // store exp and gil
        private int accumulatedExp;
        private int accumulatedGil;

        public static BattleSystem Instance { get; private set; }
        public GameDifficulty GameDifficulty => gameDifficulty;

        private void Awake()
        {
            ImplementSingleton();
        }

        private void Update()
        {
            if (Enemy.EnemySpawner.isEnemySpawningDone && PlayerCharacterBattleArrangement.isPlayerUnitSetupDone && !hasBattleStarted)
            {
                InitializeBattle();
            }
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

        private void InitializeBattle()
        {
            hasBattleStarted = true;
            deadPlayerUnits = new List<PlayerUnit>();
            enemyBrain = FindObjectOfType<EnemyAgent>();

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
            enemyUnits = FindObjectsOfType<EnemyUnit>().ToList();   // enemies will be alive at the start since they are spawned
        }

        private void StartBattleLoop()
        {
            BattleState startingState = battleState;

            GetAliveBattleUnits();
            orderedPlayerUnits = new Queue<PlayerUnit>(playerUnits.Where(playerUnit => playerUnit.CurrentHP > 0).OrderBy(playerUnit => playerUnit.Stats.Speed));

            // contigency code: feed a random enemy to the brain, in the case player kills
            // all enemies before enemy turn, otherwise ending brain training episode will 
            // produce error
            enemyBrain.FeedEnemyUnitToBrain(enemyUnits[Random.Range(0, enemyUnits.Count)]);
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
            enemyBrain.EndEpisode();

            if (battleState == BattleState.Won)
            {
                Debug.Log("yippee the player won");
                EnemyActionEvaluator.WriteNewData(hasPlayerWon: true);

                foreach (var character in FindObjectsOfType<Character>())
                {
                    character.EXP += accumulatedExp;
                }
                BattleManager.Instance.PlayerParty.TotalPartyGil += accumulatedGil;

                BattleEvent.FireBattleDoneEvent();
            }
            else if (battleState == BattleState.Lost)
            {
                Debug.Log("boohoo the player lost");
                EnemyActionEvaluator.WriteNewData(hasPlayerWon: false);
            }
        }

        private void EnemyTurn()
        {
            StartCoroutine(GoToNextEnemyAction());
        }

        private IEnumerator GoToNextEnemyAction()
        {
            foreach (var enemyUnit in enemyUnits)
            {
                enemyBrain.FeedEnemyUnitToBrain(enemyUnit);
                enemyBrain.RequestDecision();
                yield return StartCoroutine(ExecuteEnemyCommands());
            }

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

        private IEnumerator ExecuteEnemyCommands()
        {
            yield return new WaitForSecondsRealtime(1f);
            yield return StartCoroutine(EnemyCommandManager.Instance.ExecuteCommands());

        }

        private void PlayerTurn()
        {
            if (BattleManager.Instance.IsTraining)
            {
                TrainingHelper.AutomatePlayerActions(playerUnits, enemyUnits, enemyUnits.Count);
                StartCoroutine(ExecuteAutomatedPlayerActions());
            }
            else
            {
                StartCoroutine(GoToNextCharacterActions());
            }
        }

        private IEnumerator ExecuteAutomatedPlayerActions()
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
                enemyBrain.AddReward(-0.5f);

                EnemyUnit enemy = (EnemyUnit)battleUnit;
                accumulatedExp += enemy.EXP;
                accumulatedGil += enemy.Gil;
            }
            else if (battleUnit is PlayerUnit)
            {
                playerUnits.Remove(battleUnit as PlayerUnit);
                deadPlayerUnits.Add(battleUnit as PlayerUnit);
                battleUnit.GetComponent<SpriteRenderer>().color = Color.black;

                enemyBrain.AddReward(1f);
            }

            CheckBattleEnd();
        }

        private void CheckBattleEnd()
        {
            if (enemyUnits.Count == 0)
            {
                battleState = BattleState.Won;
                StartBattleLoop();
            }
            else if (playerUnits.Count == 0)
            {
                battleState = BattleState.Lost;
                StartBattleLoop();
            }
        }

        private void OnEnable()
        {
            BattleEvent.OnBattleUnitDown += RemoveBattleUnit;
        }

        private void OnDisable()
        {
            BattleEvent.OnBattleUnitDown -= RemoveBattleUnit;
        }

        public void RemoveAllCachedUnits()
        {
            deadPlayerUnits.Clear();
            playerUnits.Clear();
            enemyUnits.Clear();
        }
    }
}