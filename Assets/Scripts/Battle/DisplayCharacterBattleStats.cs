using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RPG2D.Battle
{
    public class DisplayCharacterBattleStats : MonoBehaviour
    {
        [SerializeField] private GameObject template;
        [SerializeField] private Transform playerArrangement;
        [SerializeField] private float offset = 1.5f;

        private Character[] characters;
        private List<GameObject> displays;

        private void Start()
        {
            InstantiateBattleStatsDisplays();
        }

        private void InstantiateBattleStatsDisplays()
        {
            characters = playerArrangement.GetComponentsInChildren<Character>();
            displays = new List<GameObject>();

            foreach (Character character in characters)
            {
                GameObject display = Instantiate(template, transform);
                display.transform.position = new Vector2(character.transform.parent.position.x + offset, character.transform.parent.position.y);
                UpdateBattleStatsDisplay(character, display);

                displays.Add(display);
            }
        }

        private void UpdateBattleStatsDisplay(Character character, GameObject display)
        {
            display.transform.GetChild(0).GetComponent<TMP_Text>().text = string.Format("HP: {0}/{1}", character.CurrentHP, character.Stats.HP);
            display.transform.GetChild(1).GetComponent<TMP_Text>().text = string.Format("MP: {0}/{1}", character.CurrentMP, character.Stats.MP);
        }
    }
}