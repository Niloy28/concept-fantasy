using System;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject inGameMenu;
    [SerializeField] private GameObject optionsMenu;

    private PlayerMovement playerMoveController;
    private AudioSource audioSource;
    private UIInputs menuInputs;
    private Stack<GameObject> menus;

    private static bool isGamePaused;

    public static MenuManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

        SetupMenuInputs();
        CacheReferences();

        menus = new Stack<GameObject>();
    }

    private void CacheReferences()
    {
        playerMoveController = FindObjectOfType<PlayerMovement>();
        audioSource = FindObjectOfType<AudioSource>();
    }

    private void SetupMenuInputs()
    {
        menuInputs = new UIInputs();

        menuInputs.OverworldMenu.OpenPauseMenu.performed += _ => PauseGame();
        menuInputs.OverworldMenu.OpenInGame.performed += _ => OpenInGameMenu();
        menuInputs.GlobalMenu.Back.performed += _ => GoBackToPrevMenu();
    }

    public void OpenInGameMenu()
    {
        if (menus.Count == 0)
        {
            menus.Push(inGameMenu);
            inGameMenu.SetActive(true);
        }
    }

    public void OpenOptionMenu()
    {
        if (menus.Peek() != optionsMenu)
        {
            menus.Push(optionsMenu);
            optionsMenu.SetActive(true);
        }
    }

    public void GoBackToPrevMenu()
    {
        try
        {
            GameObject currMenu = menus.Pop();

            if (currMenu == pauseMenu)
            {
                ResumeGame();
            }
            else
            {
                currMenu.SetActive(false);

                if (menus.Count != 0)
                {
                    GameObject prevMenu = menus.Peek();
                    prevMenu.SetActive(true);
                }
            }
        }
        catch (Exception)
        {
            Debug.Log("Stack Empty");
        }
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        playerMoveController.EnablePlayerMovement();
        audioSource.Play();

        isGamePaused = false;
    }

    public void PauseGame()
    {
        if (!isGamePaused)
        {
            pauseMenu.SetActive(true);
            playerMoveController.DisablePlayerMovement();
            audioSource.Pause();

            isGamePaused = true;

            menus.Push(pauseMenu);
        }
    }

    private void OnEnable()
    {
        menuInputs.Enable();
    }

    private void OnDisable()
    {
        menuInputs.Disable();
    }
}