using UnityEngine;

namespace RPG2D.Battle
{
    public abstract class BattleUnitSelectionButtonGenerator : MonoBehaviour
    {
        [SerializeField] protected GameObject battleSelectionButtonPrefab;
        [SerializeField] protected Camera battleCamera;

        protected BattleUnit[] battleUnits;

        protected abstract void AssignAliveBattleUnits();

        public void GenerateSelectionButtons(BattleUnit actionInitiator, CommandType commandType, MagicDataObject magicData = null)
        {
            bool isFirstUnit = true;

            AssignAliveBattleUnits();
            foreach (var battleUnit in battleUnits)
            {
                GameObject buttonGO = Instantiate(battleSelectionButtonPrefab, transform);
                buttonGO.name = battleUnit.UnitName;
                buttonGO.GetComponent<RectTransform>().localPosition = battleCamera.WorldToScreenPoint(battleUnit.transform.position);

                BattleSelectionButton battleSelectionButton = buttonGO.GetComponent<BattleSelectionButton>();
                battleSelectionButton.BattleUnit = battleUnit;

                // to-do:
                // add switch case here to generate commands for other actions
                // modify ActionMenu.cs to add the other actions
                BattleCommand command = null;
                switch (commandType)
                {
                    case CommandType.AttackCommand:
                        command = new AttackCommand(actionInitiator, battleUnit);
                        break;
                    case CommandType.MagicCommand:
                        command = new MagicCommand(actionInitiator, battleUnit, magicData);
                        break;
                    case CommandType.ItemCommand:
                        break;
                    default:
                        break;
                }
                battleSelectionButton.onClick.AddListener(() => PlayerCommandManager.Instance.PlayerCommands.Enqueue(command));
                battleSelectionButton.onClick.AddListener(() => StartCoroutine(BattleSystem.Instance.GoToNextCharacterActions()));

                if (isFirstUnit)
                {
                    buttonGO.GetComponent<BattleSelectionButton>().Select();
                    isFirstUnit = false;
                }
            }
        }

        public void GenerateAttackSelectionButtons(BattleUnit initiator)
        {
            GenerateSelectionButtons(initiator, CommandType.AttackCommand);
        }

        public void GenerateMagicSelectionButtons(BattleUnit initiator, MagicDataObject magicData)
        {
            GenerateSelectionButtons(initiator, CommandType.MagicCommand, magicData);
        }
    }
}