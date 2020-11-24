using UnityEngine;

namespace RPG2D.Enemy
{
    public class EnemyStats : MonoBehaviour
    {
        private int currentHP;
        private int currentMP;

        public Stats Stats { get; set; }

        public int CurrentHP {
            get => currentHP;
            set {
                currentHP = value;
                currentHP = Mathf.Clamp(currentHP, 0, Stats.HP);
            }
        }

        public int CurrentMP {
            get => currentMP;
            set {
                currentMP = value;
                currentMP = Mathf.Clamp(currentMP, 0, Stats.MP);
            }
        }

        private void Start()
        {
            CurrentHP = Stats.HP;
            CurrentMP = Stats.MP;
        }
    }
}