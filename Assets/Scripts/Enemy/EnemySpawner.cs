using RPG2D.Battle;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

using Random = UnityEngine.Random;

namespace RPG2D.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        public static bool isEnemySpawningDone;

        [SerializeField] private int minEnemyCount = 3;
        [SerializeField] private GameObject enemyTemplate;
        [SerializeField] private GameObject enemyArrangement;
        [SerializeField] private List<Transform> possibleLocations;

        public List<EnemyObject> SpawnableEnemies { get; set; } = new List<EnemyObject>();

        private void Start()
        {
            InitializeSpawning();
        }

        private void InitializeSpawning()
        {
            GetSpawnableEnemyData();
            SpawnEnemies();

            isEnemySpawningDone = true;
        }

        private void GetSpawnableEnemyData()
        {
            var enemyDatabase = Resources.Load<EnemyDatabaseObject>("Database/Enemy Database");
            string filePath = Path.Combine(Application.dataPath, @"game_data\battleSpawnData.txt");
            string spawnDataString = File.ReadAllText(filePath);
            char[] separators = new char[] { ' ' };
            var indices = spawnDataString.Split(separators, options: StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < indices.Length; i++)
            {
                SpawnableEnemies.Add(enemyDatabase.GetEnemyObject[int.Parse(indices[i])]);
            }
        }

        public void SpawnEnemies()
        {
            foreach (Transform spawnLocation in SelectSpawnLocations())
            {
                InstantiateEnemyFromTemplate(spawnLocation);
            }
        }

        private List<Transform> SelectSpawnLocations()
        {
            int noOfSpawns = Random.Range(minEnemyCount, possibleLocations.Count);
            List<Transform> spawnLocations = new List<Transform>();

            List<Transform> availableSpawnPointPool = new List<Transform>(possibleLocations);
            for (int i = 0; i < noOfSpawns; i++)
            {
                int pointIndex = Random.Range(0, availableSpawnPointPool.Count);
                spawnLocations.Add(availableSpawnPointPool[pointIndex]);
                availableSpawnPointPool.RemoveAt(pointIndex);
            }

            return spawnLocations;
        }

        private void InstantiateEnemyFromTemplate(Transform spawnLocation)
        {
            EnemyObject enemyData = SpawnableEnemies[Random.Range(0, SpawnableEnemies.Count)];
            GameObject enemyGO = Instantiate(enemyTemplate, enemyArrangement.transform);

            enemyGO.name = enemyData.EnemyName;
            enemyGO.transform.position = spawnLocation.position;
            SetupEnemyComponents(enemyData, enemyGO);
        }

        private void SetupEnemyComponents(EnemyObject enemyData, GameObject enemyGO)
        {
            SpriteRenderer spriteRenderer = enemyGO.GetComponent<SpriteRenderer>();
            EnemyUnit enemyUnit = enemyGO.GetComponent<EnemyUnit>();
            BoxCollider2D collider2D = enemyGO.GetComponent<BoxCollider2D>();

            spriteRenderer.sprite = enemyData.Sprite;
            enemyUnit.SetupEnemyUnit(enemyData);
            collider2D.size = spriteRenderer.sprite.rect.size / 64;
        }

        private void OnEnable()
        {
            BattleEvent.OnSpawnDataAvailable += InitializeSpawning;
        }

        private void OnDisable()
        {
            BattleEvent.OnSpawnDataAvailable -= InitializeSpawning;
        }
    }
}