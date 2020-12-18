using UnityEngine;

namespace RPG2D.Battle
{
    public class CreateSelectionButtons : MonoBehaviour
    {
        [SerializeField] private Canvas battleUI;
        [SerializeField] private GameObject selectionButtonTemplate;
        [SerializeField] private Vector2 characterOffset;

        private Camera mainCamera;

        private void Start()
        {
            mainCamera = Camera.main;
            AssignPlayerSelectionButtons();
            AssignEnemySelectionButtons();
        }

        private void AssignPlayerSelectionButtons()
        {
            foreach (var playerUnit in FindObjectsOfType<PlayerUnit>())
            {
                GameObject buttonGO = Instantiate(selectionButtonTemplate, battleUI.transform);
                buttonGO.name = playerUnit.UnitName;

                Vector2 screenPoint = mainCamera.WorldToScreenPoint(playerUnit.transform.position) * mainCamera.aspect;
                screenPoint += characterOffset;
                buttonGO.GetComponent<RectTransform>().anchoredPosition = screenPoint;
                buttonGO.GetComponent<BattleSelectionButton>().BattleUnit = playerUnit;
            }
        }

        private void AssignEnemySelectionButtons()
        {
            foreach (var enemyUnit in FindObjectsOfType<EnemyUnit>())
            {
                GameObject buttonGO = Instantiate(selectionButtonTemplate, transform);
                buttonGO.name = enemyUnit.UnitName;

                buttonGO.GetComponent<RectTransform>().anchoredPosition = mainCamera.WorldToScreenPoint(enemyUnit.transform.position) * mainCamera.aspect;
                buttonGO.GetComponent<BattleSelectionButton>().BattleUnit = enemyUnit;
            }
        }
    }
}