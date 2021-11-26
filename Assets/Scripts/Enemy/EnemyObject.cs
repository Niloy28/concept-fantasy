using UnityEngine;

namespace RPG2D.Enemy
{
    [CreateAssetMenu(fileName = "New Enemy", menuName = "Enemy")]
    [System.Serializable]
    public class EnemyObject : ScriptableObject
    {
        [SerializeField] private Sprite sprite;
        [SerializeField] private Stats stats;

        public string EnemyName => name;
        public Sprite Sprite => sprite;
        public Stats Stats => stats;
    }
}