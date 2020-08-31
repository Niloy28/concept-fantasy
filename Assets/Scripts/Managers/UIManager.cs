using RPG2D.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] public Canvas equipmentSelectionMenu;

    public Character CurrentCharacter { get; set; }

    public static UIManager Instance { get; private set; }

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
}
