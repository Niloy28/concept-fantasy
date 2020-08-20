using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG2D.UI
{
    public class CharacterSelectorUI : MonoBehaviour
    {
        [SerializeField] private Transform playerParty;
        [SerializeField] private Transform buttonPanel;
        [SerializeField] private Button buttonPrefab;

        private Character[] characters;
        private List<Button> instantiatedButtons;

        private delegate void OpenCharacterSpecificMenu(Character character);

        private OpenCharacterSpecificMenu characterSpecificMenu;

        private void Awake()
        {
            InstantiateAllButtons();
            gameObject.SetActive(false);
        }

        private void UpdatePartyCharacterList()
        {
            characters = playerParty.GetComponentsInChildren<Character>();
        }

        private void InstantiateAllButtons()
        {
            instantiatedButtons = new List<Button>();

            for (int i = 0; i != playerParty.childCount; i++)
            {
                Button button = Instantiate(buttonPrefab);
                button.transform.SetParent(buttonPanel, false);

                instantiatedButtons.Add(button);
            }
            MenuManager.Instance.FirstCharacterButton = instantiatedButtons[0];
        }

        public void SetupButtonFunctionality(string characterMenu)
        {
            switch (characterMenu)
            {
                case "status":
                    characterSpecificMenu = MenuManager.Instance.OpenStatusMenu;
                    break;

                case "equip":
                    characterSpecificMenu = MenuManager.Instance.OpenEquipMenu;
                    break;

                case "magic":
                    characterSpecificMenu = MenuManager.Instance.OpenMagicMenu;
                    break;
            }

            for (int i = 0; i < instantiatedButtons.Count; i++)
            {
                UpdatePartyCharacterList();

                Character character = characters[i];

                instantiatedButtons[i].GetComponentInChildren<TMP_Text>().text = character.CharacterName;
                instantiatedButtons[i].onClick.AddListener(() => characterSpecificMenu(character));
            }
        }
    }
}