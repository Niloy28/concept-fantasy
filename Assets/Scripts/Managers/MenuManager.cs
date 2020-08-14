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
        [SerializeField] private Button resumeButton;

        [Header("In-Game UI")]
        [SerializeField] private Canvas inGameMenu;
        [SerializeField] private Canvas characterSelector;
        [SerializeField] private Canvas equipMenu;
        [SerializeField] private Canvas statsMenu;
        [SerializeField] private Button firstInGameMenuButton;

        [Header("EventSystem")]
        [SerializeField] private EventSystem eventSystem;

        private Stack<Canvas> menuStack;

        public static MenuManager Instance;

        private void Awake()
        {
            ImplementSingleton();
        }

        private void Start()
        {
            menuStack = new Stack<Canvas>();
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
                menuStack.Peek().gameObject.GetComponent<CanvasGroup>().interactable = false;
            }
            menuStack.Push(menu);
            menu.gameObject.SetActive(true);
            InputManager.Instance.DisablePlayerMovement();

            if (button != null) eventSystem.SetSelectedGameObject(button.gameObject);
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

        public void OpenCharacterSelector()
        {
            OpenMenu(characterSelector);
        }

        public void OpenEquipMenu()
        {
            OpenMenu(equipMenu);
        }

        public void OpenStatsMenu(GameObject character)
        {
            OpenMenu(statsMenu);
        }

        public void OpenPauseMenu()
        {
            if (menuStack.Count == 0)
            {
                OpenMenu(pauseMenu, resumeButton);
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
                    InputManager.Instance.EnablePlayerMovement();
                }
                else
                {
                    menuStack.Peek().gameObject.SetActive(true);
                    menuStack.Peek().gameObject.GetComponent<CanvasGroup>().interactable = true;
                }
            }
            catch (Exception)
            {
                Debug.Log("Stack Empty");
            }
        }
    }
}