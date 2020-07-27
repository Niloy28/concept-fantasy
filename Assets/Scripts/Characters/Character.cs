using System;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private Job job;
    [SerializeField] private Stats stat;
    [SerializeField] private CharacterEquips characterEquips;

    private void Awake()
    {
        LoadSavedStats();
    }

    public void LoadSavedStats()
    {

    }

    public void LoadCurrentEquipment()
    {

    }

    public void UpdateSavedStats()
    {

    }
}
