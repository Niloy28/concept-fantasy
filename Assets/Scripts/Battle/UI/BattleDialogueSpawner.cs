using TMPro;
using UnityEngine;

namespace RPG2D.Battle
{
    public class BattleDialogueSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Transform dialoguePos;

        public static BattleDialogueSpawner Instance { get; set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SpawnAttackDialogue(BattleUnit initiator, BattleUnit target)
        {
            var dialogue = Instantiate(dialoguePanel, dialoguePos);
            dialogue.GetComponentInChildren<TMP_Text>().text = string.Format("{0} attacked {1}!", initiator.UnitName, target.UnitName);

            Destroy(dialogue, 1f);
        }

        public void SpawnDefendDialogue(BattleUnit battleUnit)
        {
            var dialogue = Instantiate(dialoguePanel, dialoguePos);
            dialogue.GetComponentInChildren<TMP_Text>().text = string.Format("{0} defended from future attacks!", battleUnit.UnitName);

            Destroy(dialogue, 1f);
        }

        public void SpawnSkillDialogue(BattleUnit initiator, BattleUnit target, string skillName)
        {
            var dialogue = Instantiate(dialoguePanel, dialoguePos);
            dialogue.GetComponentInChildren<TMP_Text>().text = string.Format("{0} attacked {1} with {2}!", initiator.UnitName, target.UnitName, skillName);

            Destroy(dialogue, 1f);
        }

        public void SpawnWhiteMagicDialogue(BattleUnit initiator, BattleUnit target)
        {
            var dialogue = Instantiate(dialoguePanel, dialoguePos);
            dialogue.GetComponentInChildren<TMP_Text>().text = string.Format("{0} healed {1}", initiator.UnitName, target.UnitName);

            Destroy(dialogue, 1f);
        }
    }
}