using RPG2D;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private Job job;
    [SerializeField] private Stats stats;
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