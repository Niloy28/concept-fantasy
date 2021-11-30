using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D.Battle
{
    public class BattleManager : MonoBehaviour
    {
        [SerializeField] private bool isTraining;

        public static BattleManager Instance { get; private set; }
        public PlayerPersistence PlayerParty => party;
        public bool IsTraining => isTraining;

        private Grid grid;
        private PlayerPersistence party;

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
        }

        private void Start()
        {
            CachePlayerPartyAndGrid();
        }

        private void CachePlayerPartyAndGrid()
        {
            if (party == null)
            {
                party = FindObjectOfType<PlayerPersistence>();
            }
            if (grid == null)
            {
                grid = FindObjectOfType<Grid>();
            }
        }

        private void OnEnable()
        {
            BattleEvent.OnBattleTrigger += TriggerBattle;
            BattleEvent.OnBattleDone += EndBattle;
            SceneManager.sceneLoaded += OnNewSceneLoaded;
            SceneManager.sceneUnloaded += OnBattleSceneUnloaded;
        }

        private void EndBattle()
        {
            LevelLoader.Instance.UnloadBattleScene();
        }

        private void OnBattleSceneUnloaded(Scene scene)
        {
            if (scene.name == "Battle")
            {
                grid.gameObject.SetActive(true);
                party.gameObject.SetActive(true);

                Input.InputManager.Instance.enabled = true;
            }
        }

        private void TriggerBattle()
        {
            LevelLoader.Instance.LoadBattleScene();
        }

        private void OnNewSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
        {
            if (scene.name == "Overworld")
            {
                // cache the new Grid
                grid = FindObjectOfType<Grid>();
            }
            if (scene.name == "Battle")
            {
                // disable player and tilemaps
                grid.gameObject.SetActive(false);
                party.gameObject.SetActive(false);

                Input.InputManager.Instance.enabled = false;
            }
        }

        private void OnDisable()
        {
            BattleEvent.OnBattleTrigger -= TriggerBattle;
            BattleEvent.OnBattleDone -= EndBattle;
            SceneManager.sceneLoaded -= OnNewSceneLoaded;
            SceneManager.sceneUnloaded -= OnBattleSceneUnloaded;
        }
    }
}