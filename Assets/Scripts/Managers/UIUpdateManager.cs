using UnityEngine;

namespace RPG2D.UI
{
    public class UIUpdateManager : MonoBehaviour
    {
        public static UIUpdateManager Instance { get; private set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void UpdateInfoDisplayUI(Character character, CharacterInfoDisplayUI infoDisplayUI)
        {
            infoDisplayUI.characterName.text = character.CharacterName;
            infoDisplayUI.characterPortrait.sprite = character.CharacterPortrait;
        }

        public void UpdateStatusDisplayUI(Character character, CharacterStatusDisplayUI statusDisplayUI)
        {
            statusDisplayUI.characterJob.text = character.Job.ToString();
            statusDisplayUI.level.text = character.Level.ToString();
            statusDisplayUI.hp.text = character.CurrentHP.ToString() + "/" + character.Stats.HP.ToString();
            statusDisplayUI.mp.text = character.CurrentMP.ToString() + "/" + character.Stats.MP.ToString();
            statusDisplayUI.exp.text = character.EXP.ToString();
            statusDisplayUI.attack.text = character.Stats.Attack.ToString();
            statusDisplayUI.defense.text = character.Stats.Defense.ToString();
            statusDisplayUI.magic.text = character.Stats.Magic.ToString();
            statusDisplayUI.speed.text = character.Stats.Speed.ToString();
            statusDisplayUI.luck.text = character.Stats.Luck.ToString();
        }

        public void UpdateEquipDisplayUI(CharacterEquips characterEquips, CharacterEquipDisplayUI equipDisplayUI)
        {
            equipDisplayUI.weapon.text = characterEquips.Weapon ? characterEquips.Weapon.ItemName : "Empty";
            equipDisplayUI.armor.text = characterEquips.Armor ? characterEquips.Armor.ItemName : "Empty";
            equipDisplayUI.accessory1.text = characterEquips.Accessory1 ? characterEquips.Accessory1.ItemName : "Empty";
            equipDisplayUI.accessory2.text = characterEquips.Accessory2 ? characterEquips.Accessory2.ItemName : "Empty";
        }
    }
}