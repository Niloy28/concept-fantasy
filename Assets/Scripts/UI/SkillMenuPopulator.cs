using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RPG2D.Battle
{
    public class SkillMenuPopulator : MonoBehaviour
    {
        [SerializeField] private Transform menuPanel;
        [SerializeField] private TMP_Text skillUserText;
        [SerializeField] private RectTransform content;
        [SerializeField] private Button buttonPrefab;


        public void GenerateSkillButtons(PlayerUnit playerUnit)
        {
            DestroyOldButtons();
            menuPanel.gameObject.SetActive(true);
            skillUserText.text = string.Format("Skills for {0}", playerUnit.UnitName);
            SkillDatabaseObject skillDatabase = LoadNewSkillDatabase(playerUnit.Job);

            bool isFirstButton = true;
            foreach (var skill in skillDatabase.Skills)
            {
                Button newButton = Instantiate(buttonPrefab, content);
                newButton.GetComponentInChildren<TMP_Text>().text = string.Format("{0}    {1}", skill.SkillName, skill.MPCost);
                newButton.onClick.AddListener(() => SelectTargetOfSkill(playerUnit, skill));
                if (isFirstButton)
                {
                    newButton.Select();
                }
            }
        }

        private void DestroyOldButtons()
        {
            foreach (Transform button in content.transform)
            {
                Destroy(button.gameObject);
            }
        }

        private static SkillDatabaseObject LoadNewSkillDatabase(JobType job)
        {
            string databasePath = "Skills/";

            switch (job)
            {
                case JobType.Paladin:
                    databasePath += "Physical Skill Database";
                    break;
                case JobType.WindKnight:
                    databasePath += "Aerial Skill Database";
                    break;
                case JobType.WhiteMage:
                    databasePath += "White Magic Skill Database";
                    break;
                case JobType.BlackMage:
                    databasePath += "Black Magic Skill Database";
                    break;
                default:
                    break;
            }

            return Resources.Load<SkillDatabaseObject>(databasePath);
        }

        private void SelectTargetOfSkill(PlayerUnit playerUnit, SkillDataObject skillData)
        {
            if (playerUnit.CurrentMP >= skillData.MPCost)
            {
                menuPanel.gameObject.SetActive(false);
                BattleEvent.FireSkillTargetSelectionEvent(playerUnit, skillData);
            }
        }
    }
}