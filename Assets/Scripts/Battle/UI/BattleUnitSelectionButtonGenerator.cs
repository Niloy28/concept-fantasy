using UnityEngine;

namespace RPG2D.Battle
{
    public abstract class BattleUnitSelectionButtonGenerator : MonoBehaviour
    {
        [SerializeField] protected GameObject battleSelectionButtonPrefab;

        protected BattleUnit[] battleUnits;
        protected Camera mainCamera;

        protected void Start()
        {
            mainCamera = Camera.main;
        }

        protected abstract void AssignAliveBattleUnits();

        public void GenerateSelectionButtons(BattleUnit actionInitiator)
        {
            bool isFirstUnit = true;

            AssignAliveBattleUnits();
            foreach (var battleUnit in battleUnits)
            {
                GameObject buttonGO = Instantiate(battleSelectionButtonPrefab, transform);
                buttonGO.name = battleUnit.UnitName;
                buttonGO.GetComponent<RectTransform>().anchoredPosition = mainCamera.WorldToScreenPoint(battleUnit.transform.position);

                BattleSelectionButton battleSelectionButton = buttonGO.GetComponent<BattleSelectionButton>();
                battleSelectionButton.BattleUnit = battleUnit;

                // to-do:
                // add switch case here to generate commands for other actions
                // modify ActionMenu.cs to add the other actions
                BattleCommand command = new AttackCommand(actionInitiator, battleUnit);
                battleSelectionButton.onClick.AddListener(() => PlayerCommandManager.Instance.PlayerCommands.Enqueue(command));
                battleSelectionButton.onClick.AddListener(() => StartCoroutine(BattleSystem.Instance.GoToNextCharacterActions()));

                if (isFirstUnit)
                {
                    buttonGO.GetComponent<BattleSelectionButton>().Select();
                    isFirstUnit = false;
                }
            }
        }
    }
}