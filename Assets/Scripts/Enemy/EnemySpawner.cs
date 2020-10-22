using System.Collections.Generic;
using UnityEngine;

namespace RPG2D.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private int minEnemyCount = 3;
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
            EnemyObject enemyTemplateToInstantiate = enemies[Random.Range(0, enemies.Count)];
            GameObject enemyGO = new GameObject
            {
                name = enemyTemplateToInstantiate.EnemyName
            };

            enemyGO.transform.SetParent(enemyArrangement.transform);
            enemyGO.transform.position = spawnLocation.position;
            SetupEnemyComponents(enemyTemplateToInstantiate, enemyGO);
        }

        private void SetupEnemyComponents(EnemyObject enemyData, GameObject enemyGO)
        {
            SpriteRenderer spriteRenderer = enemyGO.AddComponent<SpriteRenderer>();
            EnemyStats enemyStats = enemyGO.AddComponent<EnemyStats>();
            Rigidbody2D rb2d = enemyGO.AddComponent<Rigidbody2D>();
            BoxCollider2D collider2D = enemyGO.AddComponent<BoxCollider2D>();

            spriteRenderer.sortingLayerName = "Foreground";
            spriteRenderer.sprite = enemyData.Sprite;
            enemyStats.Stats = enemyData.Stats;
            rb2d.bodyType = RigidbodyType2D.Dynamic;
            rb2d.gravityScale = 0f;
            rb2d.freezeRotation = true;
            collider2D.size = spriteRenderer.sprite.rect.size / 64;
        }
    }
}