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

        public virtual int CurrentHP {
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
        public bool IsDefending => isDefending;

        public virtual void Attack(BattleUnit target)
        {
            isDefending = false;
            int targetDefense = target.IsDefending ? Mathf.FloorToInt(target.Stats.Defense * 2f) : target.Stats.Defense;
            int damage = Mathf.FloorToInt(Stats.Attack * (100f / (100 + targetDefense)));

            if (target != null)
            {
                if (target.CurrentHP != 0)
                {
                    target.SpawnDamageInfo(this, damage);
                    target.CurrentHP -= damage;
                }

                if (target.CurrentHP == 0)
                {
                    target.HandleBattleUnitDeath();
                }
            }
            // todo: add auto target switching
        }

        protected virtual void SpawnDamageInfo(BattleUnit initiator, int damage)
        {
            BattleTooltipSpawner.Instance.ShowDamageNumber(this, damage);
            BattleDialogueSpawner.Instance.SpawnAttackDialogue(initiator, this);
        }

        protected abstract void HandleBattleUnitDeath();

        public virtual void Defend()
        {
            isDefending = true;
            BattleDialogueSpawner.Instance.SpawnDefendDialogue(this);
        }

        public virtual void Magic(BattleUnit target, MagicDataObject magicData)
        {
            int power = magicData.Power;
            int targetDefense = target.IsDefending ? Mathf.FloorToInt(1.5f * target.Stats.Defense) : target.Stats.Defense;
            var damage = Mathf.FloorToInt(Stats.Magic * power / 100 * (100f / (100 + targetDefense)));

            // assign different actions based on magic type

            if (target != null)
            {
                if (target.CurrentHP != 0)
                {
                    target.SpawnDamageInfo(this, damage);
                    target.CurrentHP -= damage;
                }

                if (target.CurrentHP == 0)
                {
                    target.HandleBattleUnitDeath();
                }
            }
        }
    }
}