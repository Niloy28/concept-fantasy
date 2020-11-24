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

        private PlayerUnit[] playerUnits;
        private List<GameObject> displays;

        private void Start()
        {
            InstantiateBattleStatsDisplays();
        }

        private void InstantiateBattleStatsDisplays()
        {
            playerUnits = playerArrangement.GetComponentsInChildren<PlayerUnit>();
            displays = new List<GameObject>();

            foreach (var playerUnit in playerUnits)
            {
                GameObject display = Instantiate(template, transform);
                display.transform.position = new Vector2(playerUnit.transform.parent.position.x + offset, playerUnit.transform.parent.position.y);
                UpdateBattleStatsDisplay(playerUnit, display);

                displays.Add(display);
            }
        }

        private void UpdateBattleStatsDisplay(PlayerUnit playerUnit, GameObject display)
        {
            display.transform.GetChild(0).GetComponent<TMP_Text>().text = string.Format("HP: {0}/{1}", playerUnit.CurrentHP, playerUnit.Stats.HP);
            display.transform.GetChild(1).GetComponent<TMP_Text>().text = string.Format("MP: {0}/{1}", playerUnit.CurrentMP, playerUnit.Stats.MP);
        }
    }
}