using UnityEngine;
using System.Collections.Generic;

namespace RPG2D.Battle
{
    public abstract class BattleUnitSelectionButtonGenerator : MonoBehaviour
    {
        [SerializeField] protected GameObject battleSelectionButtonPrefab;
        [SerializeField] protected List<Transform> selectionButtonPositions;
        [SerializeField] protected Camera battleCamera;

        protected List<BattleUnit> battleUnits;

        protected abstract void AssignAliveBattleUnits();

        protected void GenerateSelectionButtons(BattleUnit actionInitiator, CommandType commandType, SkillDataObject skillData = null)
        {
            bool isFirstUnit = true;

            AssignAliveBattleUnits();
            foreach (var battleUnit in battleUnits)
            {
                GameObject buttonGO = Instantiate(battleSelectionButtonPrefab, transform);
                buttonGO.name = battleUnit.UnitName;

                if (selectionButtonPositions.Count == 0)
                {
                    buttonGO.GetComponent<RectTransform>().localPosition = battleCamera.WorldToScreenPoint(battleUnit.transform.position);
                }
                else
                {
                    buttonGO.GetComponent<RectTransform>().localPosition = battleCamera.WorldToScreenPoint(selectionButtonPositions[battleUnits.IndexOf(battleUnit)].position);
                }

                BattleSelectionButton battleSelectionButton = buttonGO.GetComponent<BattleSelectionButton>();
                battleSelectionButton.BattleUnit = battleUnit;

                BattleCommand command = null;
                switch (commandType)
                {
                    case CommandType.AttackCommand:
                        command = new AttackCommand(actionInitiator, battleUnit);
                        break;
                    case CommandType.SkillCommand:
                        command = new SkillCommand(actionInitiator, battleUnit, skillData);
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

        protected void GenerateAttackTargetSelectionButtons(BattleUnit initiator)
        {
            GenerateSelectionButtons(initiator, CommandType.AttackCommand);
        }

        protected virtual void GenerateSkillTargetSelectionButtons(BattleUnit initiator, SkillDataObject skillData)
        {
            GenerateSelectionButtons(initiator, CommandType.SkillCommand, skillData);
        }
    }
}