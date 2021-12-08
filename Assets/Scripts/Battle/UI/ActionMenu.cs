using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG2D.Battle
{
    public class ActionMenu : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private GameObject buttonPrefab;
        [SerializeField] private Transform actionSubMenu;

        private Button attackButton;
        private Button skillButton;
        private Button defendButton;

        public void SetupActionMenuButtons(PlayerUnit playerUnit)
        {
            PopulateActionMenu(playerUnit);
            attackButton.Select();

            attackButton.onClick.AddListener(() => SelectEnemyUnitToAttack(playerUnit));
            defendButton.onClick.AddListener(() => DefendAction(playerUnit));
            skillButton.onClick.AddListener(() => SelectSkillToUse(playerUnit));
        }

        private void PopulateActionMenu(PlayerUnit playerUnit)
        {
            nameText.text = playerUnit.UnitName;
            InstantiateMenuButtons();
        }

        private void InstantiateMenuButtons()
        {
            attackButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            attackButton.GetComponentInChildren<TMP_Text>().text = "Attack";
            defendButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            defendButton.GetComponentInChildren<TMP_Text>().text = "Defend";
            skillButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            skillButton.GetComponentInChildren<TMP_Text>().text = "Skill";
        }

        private void SelectEnemyUnitToAttack(PlayerUnit attackInitiator)
        {
            gameObject.SetActive(false);
            BattleEvent.FireAttackButtonPressedEvent(attackInitiator);
        }

        private void DefendAction(PlayerUnit playerUnit)
        {
            gameObject.SetActive(false);
            BattleEvent.FireDefendButtonPressedEvent(playerUnit);
        }

        private void SelectSkillToUse(PlayerUnit initiator)
        {
            // inefficient method of checking if skills cost
            // more MP than the character currently has
            // refactor to prevent same method used twice
            string skillDatabasePath = "Skills/";
            switch (initiator.Job)
            {
                case JobType.Paladin:
                    skillDatabasePath += "Physical Skill Database";
                    break;
                case JobType.WindKnight:
                    skillDatabasePath += "Aerial Skill Database";
                    break;
                case JobType.WhiteMage:
                    skillDatabasePath += "White Magic Skill Database";
                    break;
                case JobType.BlackMage:
                    skillDatabasePath += "Black Magic Skill Database";
                    break;
                default:
                    break;
            }
            var skillDatabase = Resources.Load<SkillDatabaseObject>(skillDatabasePath);

            var skillCosts = skillDatabase.Skills.ConvertAll(skill => skill.MPCost);
            if (initiator.CurrentMP >= skillCosts.Max())
            {
                gameObject.SetActive(false);
                FindObjectOfType<SkillMenuPopulator>().GenerateSkillButtons(initiator);
            }
        }
    }
}