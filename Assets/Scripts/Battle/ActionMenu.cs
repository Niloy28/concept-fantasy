using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG2D.Battle
{
    public class ActionMenu : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Button attackButton;
        [SerializeField] private Button magicButton;
        [SerializeField] private Button defendButton;
        [SerializeField] private Button runButton;

        private void PopulateActionMenu(PlayerUnit playerUnit)
        {
            nameText.text = playerUnit.UnitName;
        }

        public void SetupActionMenuButtons(PlayerUnit playerUnit)
        {
            PopulateActionMenu(playerUnit);
            attackButton.Select();

            attackButton.onClick.AddListener(() => SelectEnemyUnitToAttack(playerUnit));
        }

        private void SelectEnemyUnitToAttack(PlayerUnit playerUnit)
        {
            gameObject.SetActive(false);
            BattleEvent.FireAttackButtonPressedEvent(playerUnit);
        }
    }
}