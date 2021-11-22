using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using RPG2D.Enemy;
using System;

namespace RPG2D.Battle
{
    public class BattleTriggerZone : MonoBehaviour
    {
        [SerializeField] private List<EnemyObject> spawnableEnemies;
        [SerializeField] private BattleSpawnDataCarrier spawnDataCarrier;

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
                StartCoroutine(TriggerBattleAtRandom());
            }
        }

        private IEnumerator TriggerBattleAtRandom()
        {
            // load battle scene
            var activeSceneIndex = SceneManager.GetActiveScene().buildIndex;

            // create an object that carries the spawnableEnemies list
            // have this object mimic the player position (for restore)
            spawnDataCarrier.EnemySpawnData = spawnableEnemies;
            yield return SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive);
            // move this object to the battle scene
            // find enemy spawner and populate the enemy list there
            // done in the object
            spawnDataCarrier.Execute("Battle");
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Battle"));
            SceneManager.UnloadSceneAsync(SceneManager.GetSceneByBuildIndex(activeSceneIndex));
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