using RPG2D.Item;
using RPG2D.AI;
using UnityEngine;

namespace RPG2D.Battle
{
    public class PlayerUnit : BattleUnit
    {
        private SerializableDictionary<CharacterEquipmentType, EquipmentObject> equips;

        public SerializableDictionary<CharacterEquipmentType, EquipmentObject> Equips => equips;

        public override int CurrentHP {
            get => base.CurrentHP;
            set {
                base.CurrentHP = value;
                BattleEvent.FirePlayerUnitDamagedEvent(this);
            }
        }

        public void SetupPlayerUnit(Character characterData)
        {
            unitName = characterData.CharacterName;
            stats = characterData.Stats;
            CurrentHP = characterData.CurrentHP;
            CurrentMP = characterData.CurrentMP;
            equips = characterData.Equips;
        }

        public override void Attack(BattleUnit target)
        {
            base.Attack(target);

            int targetDefense = target.IsDefending ? Mathf.FloorToInt(target.Stats.Defense * 1.5f) : target.Stats.Defense;
            int damage = Mathf.FloorToInt(Stats.Attack * (100f / (100 + targetDefense)));
            BattleDataRecorder.CumulativeDamageDealt += damage;
        }

        protected override void HandleBattleUnitDeath()
        {
            BattleSystem.Instance.RemoveBattleUnit(this);
        }
    }
}