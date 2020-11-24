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
    }
}