using System.Collections.Generic;
using UnityEngine;
using RPG2D.Enemy;
using UnityEngine.SceneManagement;

namespace RPG2D.Battle
{
    internal class BattleSpawnDataCarrier : MonoBehaviour, ISceneMoveable
    {
        public List<EnemyObject> EnemySpawnData { get; set; } = new List<EnemyObject>();

        public void ExecuteAfterSceneChange()
        {
            BattleEvent.FireSpawnDataAvailableEvent();
        }

        public void MoveToScene(Scene scene)
        {
            SceneManager.MoveGameObjectToScene(gameObject, scene);
        }

        public void Execute(string sceneName)
        {
            MoveToScene(SceneManager.GetSceneByName(sceneName));
            ExecuteAfterSceneChange();
        }
    }
}