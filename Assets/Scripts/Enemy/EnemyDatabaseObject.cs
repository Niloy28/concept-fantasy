using UnityEngine;

namespace RPG2D.Enemy
{
    [CreateAssetMenu(fileName = "Enemy Database", menuName = "Enemy Database")]
    public class EnemyDatabaseObject : ScriptableObject
    {
        [SerializeField] private SerializableHashSet<EnemyObject> enemies;

        public SerializableHashSet<EnemyObject> Enemies => enemies;
    }
}