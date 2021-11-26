using UnityEngine;
using System.Collections.Generic;

namespace RPG2D.Enemy
{
    [CreateAssetMenu(fileName = "Enemy Database", menuName = "Enemy Database")]
    public class EnemyDatabaseObject : ScriptableObject, ISerializationCallbackReceiver
    {
        [SerializeField] private EnemyObject[] enemies;

        public Dictionary<int, EnemyObject> GetEnemyObject { get; private set; }
        public Dictionary<EnemyObject, int> GetEnemyID { get; private set; }

        public EnemyObject[] Enemies => enemies;

        public void OnAfterDeserialize()
        {
            GetEnemyID = new Dictionary<EnemyObject, int>();
            GetEnemyObject = new Dictionary<int, EnemyObject>();

            for (int i = 0; i < enemies.Length; ++i)
            {
                GetEnemyObject[i] = enemies[i];
                GetEnemyID[enemies[i]] = i;
            }
        }

        public void OnBeforeSerialize()
        {
        }
    }
}