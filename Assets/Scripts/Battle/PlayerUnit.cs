using UnityEngine;
using RPG2D.Item;

namespace RPG2D.Battle
{
    public class PlayerUnit : BattleUnit
    {
        private SerializableDictionary<CharacterEquipmentType, EquipmentObject> equips;

        public SerializableDictionary<CharacterEquipmentType, EquipmentObject> Equips => equips;

        public void SetupPlayerUnit(Character characterData)
        {
            unitName = characterData.CharacterName;
            stats = characterData.Stats;
            CurrentHP = characterData.CurrentHP;
            CurrentMP = characterData.CurrentMP;
            equips = characterData.Equips;
        }

        protected override void HandleBattleUnitDeath()
        {
            BattleSystem.Instance.RemoveBattleUnit(this);
        }

        protected override void SpawnDamageInfo(BattleUnit initiator, int damage)
        {
            base.SpawnDamageInfo(initiator, damage);
            BattleEvent.FirePlayerUnitDamagedEvent(this);
        }
    }
}