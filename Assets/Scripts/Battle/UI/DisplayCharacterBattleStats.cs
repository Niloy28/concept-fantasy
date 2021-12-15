using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG2D.Battle
{
    public class DisplayCharacterBattleStats : MonoBehaviour
    {
        [SerializeField] private GameObject template;
        [SerializeField] private Transform playerArrangement;
        [SerializeField] private Transform[] statDisplayLocations;
        [SerializeField] private float offset = 1.5f;

        private List<PlayerUnit> playerUnits;
        private Dictionary<PlayerUnit, GameObject> displays;

        private void Start()
        {
            InstantiateBattleStatsDisplays();
        }

        private void InstantiateBattleStatsDisplays()
        {
            playerUnits = playerArrangement.GetComponentsInChildren<PlayerUnit>().ToList();
            displays = new Dictionary<PlayerUnit, GameObject>();

            // generate display panel for each character
            // save them in a dictionary to update stats display later
            foreach (var playerUnit in playerUnits)
            {
                GameObject display = Instantiate(template, transform);
                if (statDisplayLocations.Length == 0)
                {
                    display.transform.position = new Vector2(playerUnit.transform.parent.position.x + offset, playerUnit.transform.parent.position.y);
                }
                else
                {
                    display.transform.position = statDisplayLocations[playerUnits.IndexOf(playerUnit)].position;
                }
                displays.Add(playerUnit, display);

                UpdateBattleStatsDisplay(playerUnit);
            }
        }

        private void UpdateBattleStatsDisplay(PlayerUnit playerUnit)
        {
            // when this method is called before any stats are created
            if (displays == null || !displays.ContainsKey(playerUnit)) return;

            GameObject display = displays[playerUnit];
            display.transform.GetChild(0).GetComponent<TMP_Text>().text = playerUnit.UnitName;
            display.transform.GetChild(1).GetComponent<TMP_Text>().text = string.Format("HP: {0}/{1}", playerUnit.CurrentHP, playerUnit.Stats.HP);
            display.transform.GetChild(2).GetComponent<TMP_Text>().text = string.Format("MP: {0}/{1}", playerUnit.CurrentMP, playerUnit.Stats.MP);
        }

        private void OnEnable()
        {
            BattleEvent.OnPlayerUnitDamaged += UpdateBattleStatsDisplay;
        }

        private void OnDisable()
        {
            BattleEvent.OnPlayerUnitDamaged -= UpdateBattleStatsDisplay;
        }
    }
}