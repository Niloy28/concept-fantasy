using RPG2D;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private Sprite characterPortrait;
    [SerializeField] private Job job;
    [SerializeField] private Stats stats;
    [SerializeField] private CharacterEquips characterEquips;

    private int currentHP;
    private int currentMP;

    public int CurrentHP
    {
        get => currentHP;
        set
        {
            currentHP = value;
            if (CurrentHP > Stats.HP) currentHP = Stats.HP;
        }
    }

    public int CurrentMP
    {
        get => currentMP;
        set
        {
            currentMP = value;
            if (CurrentMP > Stats.MP) currentMP = Stats.MP;
        }
    }

    public string CharacterName => gameObject.name.Split()[0];
    public Sprite CharacterPortrait => characterPortrait;
    public Job Job => job;
    public int Level { get; set; }
    public Stats Stats => stats;
    public int EXP { get; set; }
    public int EXPForNextLevel { get; set; }
    public CharacterEquips CharacterEquips => characterEquips;
}