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

        public virtual int CurrentHP
        {
            get => currentHP;
            set
            {
                currentHP = value;
                currentHP = Mathf.Clamp(currentHP, 0, Stats.HP);
            }
        }

        public virtual int CurrentMP
        {
            get => currentMP;
            set
            {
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

            int damage = Mathf.FloorToInt(Stats.Attack * (100f / (120 + target.Stats.Defense)));
            if (target.IsDefending) damage /= 2;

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

        public virtual void UseSkill(BattleUnit target, SkillDataObject skillData)
        {
            switch (skillData.SkillType)
            {
                case SkillType.Physical:
                    UsePhysicalSkill(target, skillData);
                    break;
                case SkillType.Aerial:
                    UseAerialSkill(target, skillData);
                    break;
                case SkillType.BlackMagic:
                    UseBlackMagic(target, skillData);
                    break;
                case SkillType.WhiteMagic:
                    UseWhiteMagic(target, skillData);
                    break;
                default:
                    break;
            }

            CurrentMP -= skillData.MPCost;
            if (target != null && target.CurrentHP == 0)
            {
                target.HandleBattleUnitDeath();
            }
        }

        protected void UseAerialSkill(BattleUnit target, SkillDataObject skillData)
        {
            int damage = Mathf.FloorToInt(Stats.Attack * 2f * skillData.Power * (100f / (100f + target.Stats.Defense)));

            if (target != null && target.CurrentHP != 0)
            {
                BattleTooltipSpawner.Instance.ShowDamageNumber(target, damage);
                BattleDialogueSpawner.Instance.SpawnSkillDialogue(this, target, skillData.SkillName);
                target.CurrentHP -= damage;
            }
        }

        protected void UsePhysicalSkill(BattleUnit target, SkillDataObject skillData)
        {
            int damage = Mathf.FloorToInt((Stats.Attack + (target.Stats.Defense * 0.5f)) * skillData.Power * (100f / (100f + target.Stats.Defense)));

            if (target != null && target.CurrentHP != 0)
            {
                BattleTooltipSpawner.Instance.ShowDamageNumber(target, damage);
                BattleDialogueSpawner.Instance.SpawnSkillDialogue(this, target, skillData.SkillName);
                target.CurrentHP -= damage;
            }
        }

        protected void UseBlackMagic(BattleUnit target, SkillDataObject skillData)
        {
            int damage = Mathf.FloorToInt((Stats.Magic * skillData.Power / 20) - target.Stats.Defense);

            if (target != null && target.CurrentHP != 0)
            {
                BattleTooltipSpawner.Instance.ShowDamageNumber(target, damage);
                BattleDialogueSpawner.Instance.SpawnSkillDialogue(this, target, skillData.SkillName);
                target.CurrentHP -= damage;
            }
        }

        protected void UseWhiteMagic(BattleUnit target, SkillDataObject skillData)
        {
            int recoverAmount = Mathf.FloorToInt(Mathf.Max(target.currentHP / 5f, Stats.Magic * skillData.Power * Random.Range(1f, 1.5f) / 50));
            target.CurrentHP += recoverAmount;
            BattleDialogueSpawner.Instance.SpawnWhiteMagicDialogue(this, target);
        }
    }
}