using System.Collections.Generic;
using UnityEngine;
using RPG2D.Enemy;
using System.IO;

namespace RPG2D.Battle
{
    public class BattleTriggerZone : MonoBehaviour
    {
        [SerializeField] private List<EnemyObject> spawnableEnemies;

        private static Vector3 oldPosition;
        private static readonly float distanceTraveledTillNextBattle = 3f;
        private bool isPlayerInZone;
        private GameObject playerObj;

        private void Start()
        {
            playerObj = GameObject.FindGameObjectWithTag("Player");
            oldPosition = playerObj.transform.position;
        }

        private void FixedUpdate()
        {
            if (isPlayerInZone && Vector3.Distance(playerObj.transform.position, oldPosition) >= distanceTraveledTillNextBattle && UnityEngine.Random.Range(0f, 1f) >= 0.1f)
            {
                oldPosition = playerObj.transform.position;
                TriggerBattleAtRandom();
            }
        }

        private void TriggerBattleAtRandom()
        {
            var enemyDatabase = Resources.Load<EnemyDatabaseObject>("Database/Enemy Database");
            var spawnDataString = "";

            foreach (var spawnableEnemy in spawnableEnemies)
            {
                spawnDataString += string.Concat(enemyDatabase.GetEnemyID[spawnableEnemy], " ");
            }
            string filePath = Path.Combine(Application.dataPath, @"game_data\battleSpawnData.txt");
            File.WriteAllText(filePath, spawnDataString);

            LevelLoader.Instance.LoadBattleScene();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                isPlayerInZone = true;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                isPlayerInZone = false;
            }
        }
    }
}