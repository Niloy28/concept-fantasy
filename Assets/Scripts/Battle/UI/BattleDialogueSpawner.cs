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
    }
}