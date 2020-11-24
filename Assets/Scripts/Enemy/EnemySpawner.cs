using RPG2D.Battle;
using System.Collections.Generic;
using UnityEngine;

namespace RPG2D.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private int minEnemyCount = 3;
        [SerializeField] private GameObject enemyTemplate;
        [SerializeField] private List<EnemyObject> enemies;
        [SerializeField] private List<Transform> possibleLocations;

        private void Start()
        {
            SpawnEnemies();
        }

        private void SpawnEnemies()
        {
            GameObject enemyArrangement = new GameObject
            {
                name = "Enemy Arrangement"
            };

            foreach (Transform spawnLocation in SelectSpawnLocations())
            {
                InstantiateEnemyFromTemplate(enemyArrangement, spawnLocation);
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

        private void InstantiateEnemyFromTemplate(GameObject enemyArrangement, Transform spawnLocation)
        {
            EnemyObject enemyData = enemies[Random.Range(0, enemies.Count)];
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
    }
}