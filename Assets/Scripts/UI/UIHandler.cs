using System;
using System.Collections.Generic;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    private List<Button> buttons;
    private UIInputs uiInputs;
    private Vector2 menuNavigateData;
    private int selectedButton;
    private bool isButtonPressed;

    private void Awake()
    {
        SetupUINavigation();
    }

    private void Start()
    {
        GetAllChildrenButtons();
    }

    private void Update()
    {
        HandleButtonSelection();
        if (isButtonPressed)
        {
            HandleButtonPress();
        }
    }

    private void HandleButtonSelection()
    {
        if (menuNavigateData.y > 0)
        {
            selectedButton--;
        }
        else if (menuNavigateData.y < 0)
        {
            selectedButton++;
        }
        selectedButton = Mathf.Clamp(selectedButton, 0, buttons.Count - 1);

        foreach (Button button in buttons)
        {
            button.SetButtonSelected(false);
        }
        buttons[selectedButton].SetButtonSelected(true);
    }

    private void HandleButtonPress()
    {
        isButtonPressed = false;

        buttons[selectedButton].ButtonPressRoutine();
    }

    private void SetupUINavigation()
    {
        uiInputs = new UIInputs();

        uiInputs.Menu.Navigate.performed += ctx => menuNavigateData = ctx.ReadValue<Vector2>();
        uiInputs.Menu.Navigate.canceled += _ => menuNavigateData = Vector2.zero;

        uiInputs.Menu.Select.performed += _ => isButtonPressed = true;
        uiInputs.Menu.Back.performed += _ => isButtonPressed = false;
    }

    private void GetAllChildrenButtons()
    {
        buttons = new List<Button>();

        foreach (Transform child in transform)
        {
            buttons.Add(child.gameObject.GetComponent<Button>());
        }
    }

    private void OnEnable()
    {
        uiInputs.Enable();
    }

    private void OnDisable()
    {
        uiInputs.Disable();
    }
}
