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

        private static readonly float delayBetweenBattles = 10f;
        private static float timer;
        private bool isPlayerInZone;

        private void FixedUpdate()
        {
            if (isPlayerInZone && timer >= delayBetweenBattles && UnityEngine.Random.Range(0f, 1f) >= 0.1f)
            {
                timer = 0f;
                StartCoroutine(TriggerBattleAtRandom());
            }
            timer += Time.fixedUnscaledDeltaTime;
        }

        private IEnumerator TriggerBattleAtRandom()
        {
            // unload essentials first
            yield return SceneManager.UnloadSceneAsync("Essentials");

            // load battle scene
            var activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene("Battle", LoadSceneMode.Additive);

            yield return new WaitForSeconds(2f);
            // create an object that carries the spawnableEnemies list
            // have this object mimic the player position (for restore)
            spawnDataCarrier.EnemySpawnData = spawnableEnemies;
            spawnDataCarrier.transform.position = GameObject.FindGameObjectWithTag("Player").transform.position;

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