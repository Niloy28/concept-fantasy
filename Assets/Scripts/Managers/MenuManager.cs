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
        [Header("Pause Menu")]
        [SerializeField] private Canvas pauseMenu;

        [SerializeField] private Canvas optionsMenu;
        [SerializeField] private Button firstPauseMenuButton;

        [Header("In-Game UI")]
        [SerializeField] private Canvas inGameMenu;
        [SerializeField] private Canvas characterSelectorMenu;
        [SerializeField] private Canvas equipMenu;
        [SerializeField] private Canvas statusMenu;
        [SerializeField] private Button firstInGameMenuButton;

        private EventSystem eventSystem;
        private Stack<Canvas> menuStack;
        private Stack<Button> selectedButtons;

        public static MenuManager Instance;

        public Button FirstCharacterButton { get; set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void Start()
        {
            eventSystem = EventSystem.current;
            menuStack = new Stack<Canvas>();
            selectedButtons = new Stack<Button>();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public void OpenMenu(Canvas menu, Button button = null)
        {
            if (menuStack.Count != 0)
            {
                CanvasGroup canvasGroup = menuStack.Peek().gameObject.GetComponent<CanvasGroup>();

                if (canvasGroup != null)
                {
                    canvasGroup.interactable = false;
                }
            }
            
            if (menuStack.Count == 0 || menuStack.Peek() != menu)
            {
                menuStack.Push(menu);
                menu.gameObject.SetActive(true);
                InputManager.Instance.DisablePlayerMovement();
            }
            
            if (button != null)
            {
                eventSystem.SetSelectedGameObject(button.gameObject);
                selectedButtons.Push(button);
            }
            //selectedButtons.Push(eventSystem.currentSelectedGameObject.GetComponent<Button>());
        }

        public void OpenOptionsMenu()
        {
            menuStack.Push(optionsMenu);
            optionsMenu.gameObject.SetActive(true);
        }

        public void OpenInGameMenu()
        {
            if (menuStack.Count == 0)
            {
                OpenMenu(inGameMenu, firstInGameMenuButton);
            }
        }

        public void OpenCharacterSelector(string characterMenuToOpen)
        {
            CharacterSelectorUI characterSelectorUI = characterSelectorMenu.GetComponent<CharacterSelectorUI>();

            characterSelectorUI.SetupButtonFunctionality(characterMenuToOpen);
            OpenMenu(characterSelectorMenu, FirstCharacterButton);
        }

        public void OpenEquipMenu(Character character)
        {
            OpenMenu(equipMenu);
        }

        public void OpenStatusMenu(Character character)
        {
            CharacterInfoDisplayUI infoDisplayUI = statusMenu.GetComponent<CharacterInfoDisplayUI>();
            CharacterStatusDisplayUI statusDisplayUI = statusMenu.GetComponent<CharacterStatusDisplayUI>();
            CharacterEquipDisplayUI equipDisplayUI = statusMenu.GetComponent<CharacterEquipDisplayUI>();

            UIUpdateManager.Instance.UpdateInfoDisplayUI(character, infoDisplayUI);
            UIUpdateManager.Instance.UpdateStatusDisplayUI(character, statusDisplayUI);
            UIUpdateManager.Instance.UpdateEquipDisplayUI(character.CharacterEquips, equipDisplayUI);

            OpenMenu(statusMenu);
        }

        public void OpenMagicMenu(Character character)
        {
        }

        public void OpenPauseMenu()
        {
            if (menuStack.Count == 0)
            {
                OpenMenu(pauseMenu, firstPauseMenuButton);
            }
        }

        public void GoBackToPrevMenu()
        {
            try
            {
                Canvas currMenu = menuStack.Pop();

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
                        if (menuStack.Count == selectedButtons.Count - 1)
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