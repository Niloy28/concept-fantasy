using RPG2D.Input;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RPG2D.UI
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private SerializableDictionary<MenuType, Canvas> menus;

        private EventSystem eventSystem;
        private Stack<Canvas> menuStack;
        private Stack<Button> selectedButtons;

        private List<Canvas> debugMenus;
        private List<Button> debugButtons;

        private void Update()
        {
            debugMenus = new List<Canvas>(menuStack);
            debugButtons = new List<Button>(selectedButtons);
        }

        public static MenuManager Instance { get; private set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void Start()
        {
            CacheReferences();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        private void CacheReferences()
        {
            eventSystem = EventSystem.current;
            menuStack = new Stack<Canvas>();
            selectedButtons = new Stack<Button>();
        }

        public void OpenMenu(MenuType menuType)
        {
            Canvas menu = menus[menuType];

            if (menuStack.Count != 0 && menuStack.Peek() != menu)
            {
                CanvasGroup canvasGroup = menuStack.Peek().gameObject.GetComponent<CanvasGroup>();

                if (canvasGroup != null)
                {
                    canvasGroup.interactable = false;
                }
            }

            // open if no menu already no menu open (for in-game and pause menu)
            // also do not open multiple instances of same menu
            if (menuStack.Count == 0 || menuStack.Peek() != menu)
            {
                menuStack.Push(menu);
                menu.gameObject.SetActive(true);
                InputManager.Instance.DisablePlayerMovement();
            }

            var buttonRef = menu.GetComponent<FirstCanvasButton>();
            if (buttonRef != null)
            {
                Button button = buttonRef.Button;

                eventSystem.SetSelectedGameObject(button.gameObject);
                if (!selectedButtons.Contains(button))
                {
                    selectedButtons.Push(button);
                }
            }
        }

        public void OpenOptionsMenu()
        {
            Canvas optionMenu = menus[MenuType.OptionMenu];
            menuStack.Push(optionMenu);
            optionMenu.gameObject.SetActive(true);
        }

        public void OpenInGameMenu()
        {
            OpenMenu(MenuType.InGameMenu);
        }

        public void OpenCharacterSelector(string menuToOpen)
        {
            Canvas characterSelectorMenu = menus[MenuType.CharacterSelectorMenu];

            CharacterSelectorUI characterSelectorUI = characterSelectorMenu.GetComponent<CharacterSelectorUI>();

            characterSelectorUI.SetupButtonFunctionality(menuToOpen);
            OpenMenu(MenuType.CharacterSelectorMenu);
        }

        public void OpenEquipMenu(Character character)
        {
            Canvas equipMenu = menus[MenuType.EquipMenu];

            CharacterInfoDisplayUI infoDisplayUI = equipMenu.GetComponent<CharacterInfoDisplayUI>();
            CharacterEquipDisplayUI equipDisplayUI = equipMenu.GetComponent<CharacterEquipDisplayUI>();

            UIUpdate.UpdateInfoDisplayUI(character, infoDisplayUI);
            UIUpdate.UpdateEquipDisplayUI(character.CharacterEquips, equipDisplayUI);

            UIManager.Instance.CurrentCharacter = character;
            OpenMenu(MenuType.EquipMenu);
        }

        public void OpenEquipmentSelectionMenu()
        {
            OpenMenu(MenuType.EquipmentSelectionMenu);
        }

        public void OpenStatusMenu(Character character)
        {
            Canvas statusMenu = menus[MenuType.StatusMenu];

            CharacterInfoDisplayUI infoDisplayUI = statusMenu.GetComponent<CharacterInfoDisplayUI>();
            CharacterStatusDisplayUI statusDisplayUI = statusMenu.GetComponent<CharacterStatusDisplayUI>();
            CharacterEquipDisplayUI equipDisplayUI = statusMenu.GetComponent<CharacterEquipDisplayUI>();

            UIUpdate.UpdateInfoDisplayUI(character, infoDisplayUI);
            UIUpdate.UpdateStatusDisplayUI(character, statusDisplayUI);
            UIUpdate.UpdateEquipDisplayUI(character.CharacterEquips, equipDisplayUI);

            OpenMenu(MenuType.StatusMenu);
        }

        public void OpenMagicMenu(Character character)
        {
            
        }

        public void OpenPauseMenu()
        {
            if (menuStack.Count == 0)
            {
                OpenMenu(MenuType.PauseMenu);
            }
        }

        public void GoBackToPrevMenu()
        {
            try
            {
                Canvas currMenu = menuStack.Pop();

                CanvasGroup oldMenuCanvasGroup = currMenu.GetComponent<CanvasGroup>();
                if (oldMenuCanvasGroup != null)
                {
                    oldMenuCanvasGroup.interactable = true;
                }

                currMenu.gameObject.SetActive(false);

                if (menuStack.Count == 0)
                {
                    selectedButtons.Clear();
                    InputManager.Instance.EnablePlayerMovement();
                }
                else
                {
                    menuStack.Peek().gameObject.SetActive(true);
                    CanvasGroup canvasGroup = menuStack.Peek().gameObject.GetComponent<CanvasGroup>();

                    if (canvasGroup != null)
                    {
                        canvasGroup.interactable = true;
                    }

                    try
                    {
                        while (menuStack.Count < selectedButtons.Count)
                        {
                            _ = selectedButtons.Pop();
                        }

                        eventSystem.SetSelectedGameObject(selectedButtons.Peek().gameObject);
                    }
                    catch (Exception)
                    {
                        Debug.Log("Button Stack Empty.");
                    }
                }
            }
            catch (Exception)
            {
                Debug.Log("Menu Stack Empty");
            }
        }
    }
}