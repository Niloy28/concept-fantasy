using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D.Battle
{
    public class BattleManager : MonoBehaviour
    {
        [Header("Enemy AI Params")]
        [SerializeField] private bool isTraining;
        [SerializeField] private GameDifficulty gameDifficulty;

        public static BattleManager Instance { get; private set; }
        public int BattleTurn { get; set; }
        public PlayerPersistence PlayerParty => party;
        public bool IsTraining => isTraining;
        public GameDifficulty GameDifficulty => gameDifficulty;

        private Grid grid;
        private PlayerPersistence party;
        private AudioSource audioSource;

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
            CacheReferences();
        }

        private void CacheReferences()
        {
            if (party == null)
            {
                party = FindObjectOfType<PlayerPersistence>();
            }
            if (grid == null)
            {
                grid = FindObjectOfType<Grid>();
            }
            if (audioSource == null)
            {
                audioSource = FindObjectOfType<AudioSource>();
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
            if (scene.name.Contains("Battle"))
            {
                grid.gameObject.SetActive(true);
                party.gameObject.SetActive(true);
                audioSource.Play();

                Input.InputManager.Instance.enabled = true;
            }
        }

        private void TriggerBattle()
        {
            LevelLoader.Instance.LoadBattleScene();
        }

        private void OnNewSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
        {
            if (scene.name.Contains("Overworld"))
            {
                // cache the new Grid and AudioSource
                grid = FindObjectOfType<Grid>();
                audioSource = FindObjectOfType<AudioSource>();
            }
            if (scene.name.Contains("Battle"))
            {
                // disable player, tilemaps and non-battle music
                grid.gameObject.SetActive(false);
                party.gameObject.SetActive(false);
                audioSource.Stop();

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