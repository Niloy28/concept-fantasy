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
        private Button magicButton;
        private Button defendButton;

        public void SetupActionMenuButtons(PlayerUnit playerUnit)
        {
            PopulateActionMenu(playerUnit);
            attackButton.Select();

            attackButton.onClick.AddListener(() => SelectEnemyUnitToAttack(playerUnit));
            defendButton.onClick.AddListener(() => DefendAction(playerUnit));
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
            magicButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            magicButton.GetComponentInChildren<TMP_Text>().text = "Magic";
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
    }
}