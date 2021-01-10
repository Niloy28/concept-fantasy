using UnityEngine;

namespace RPG2D.Battle
{
    public abstract class BattleUnit : MonoBehaviour
    {
        protected Stats stats;
        protected bool isDefending;
        protected string unitName;
        protected int currentHP;
        protected int currentMP;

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
        public Stats Stats => stats;
        public string UnitName => unitName;

        public void Attack(BattleUnit target)
        {
            int damage = Mathf.FloorToInt(Stats.Attack * (100f / (100 + target.Stats.Defense)));
            if (target != null)
            {
                if (target.CurrentHP != 0)
                {
                    BattleTooltipSpawner.Instance.ShowDamageNumber(target, damage);
                    BattleDialogueSpawner.Instance.SpawnAttackDialogue(this, target);
                }
                
                target.CurrentHP -= damage;
                if (target.currentHP == 0)
                {
                    BattleEvent.FireBattleUnitDownEvent(target);
                    Destroy(target.gameObject, 1f);
                }
            }
            // todo: add auto enemy switching
        }

        protected void Defend()
        {
            isDefending = true;
        }
    }
}