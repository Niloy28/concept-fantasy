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
            AssignBattleUnits();
        }

        protected abstract void AssignBattleUnits();

        public void GenerateSelectionButtons(BattleUnit actionInitiator)
        {
            bool isFirstUnit = true;

            foreach (var battleUnit in battleUnits)
            {
                GameObject buttonGO = Instantiate(battleSelectionButtonPrefab, transform);
                buttonGO.name = battleUnit.UnitName;
                buttonGO.GetComponent<RectTransform>().anchoredPosition = mainCamera.WorldToScreenPoint(battleUnit.transform.position);
                BattleSelectionButton battleSelectionButton = buttonGO.GetComponent<BattleSelectionButton>();
                battleSelectionButton.BattleUnit = battleUnit;
                battleSelectionButton.onClick.AddListener(() => actionInitiator.Attack(battleSelectionButton.BattleUnit));

                if (isFirstUnit)
                {
                    buttonGO.GetComponent<BattleSelectionButton>().Select();
                    isFirstUnit = false;
                }
            }
        }
    }
}