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
        private Button runButton;

        public void SetupActionMenuButtons(PlayerUnit playerUnit)
        {
            PopulateActionMenu(playerUnit);
            attackButton.Select();

            attackButton.onClick.AddListener(() => SelectEnemyUnitToAttack(playerUnit));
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
            magicButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            magicButton.GetComponentInChildren<TMP_Text>().text = "Magic";
            defendButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            defendButton.GetComponentInChildren<TMP_Text>().text = "Defend";
            runButton = Instantiate(buttonPrefab, actionSubMenu).GetComponent<Button>();
            runButton.GetComponentInChildren<TMP_Text>().text = "Run";
        }

        private void SelectEnemyUnitToAttack(PlayerUnit attackInitiator)
        {
            gameObject.SetActive(false);
            BattleEvent.FireAttackButtonPressedEvent(attackInitiator);
        }
    }
}