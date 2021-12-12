using Newtonsoft.Json;
using UnityEngine;
using RPG2D.RNG;

namespace RPG2D
{
    public class StatsGenerator : MonoBehaviour
    {
        [Header("HP Only")]
        [SerializeField] private int hpMean = 40;
        [SerializeField] private int hpVariance = 5;

        [Header("MP Only")]
        [SerializeField] private int mpMean = 20;
        [SerializeField] private int mpVariance = 2;

        [Header("Other Stats")]
        [SerializeField] private int statMean = 15;
        [SerializeField] private int statVariance = 1;

        private Character[] characters;
        private SerializableDictionary<JobType, StatsModifier> modifierPairs;

        private void Start()
        {
            CacheCharacters();
            LoadStatsModifierFromJSON();
            GenerateStatsForAllCharacters();

            Destroy(gameObject);
        }

        private void CacheCharacters()
        {
            characters = FindObjectsOfType<Character>();
        }

        private void LoadStatsModifierFromJSON()
        {
            string statsMod = Resources.Load("Stats/statsMod").ToString();
            modifierPairs = new SerializableDictionary<JobType, StatsModifier>();

            modifierPairs = JsonConvert.DeserializeObject<SerializableDictionary<JobType, StatsModifier>>(statsMod);
        }

        private void GenerateStatsForAllCharacters()
        {
            foreach (Character character in characters)
            {
                GenerateStats(character);
            }
        }

        private void GenerateStats(Character character)
        {
            Stats characterStats = character.Stats;

            characterStats.hp = RNGHelper.RandomAroundMean(hpMean, hpVariance);
            characterStats.mp = RNGHelper.RandomAroundMean(mpMean, mpVariance);
            characterStats.attack = RNGHelper.RandomAroundMean(statMean, statVariance);
            characterStats.defense = RNGHelper.RandomAroundMean(statMean, statVariance);
            characterStats.magic = RNGHelper.RandomAroundMean(statMean, statVariance);
            characterStats.speed = RNGHelper.RandomAroundMean(statMean, statVariance);
            characterStats.luck = RNGHelper.RandomAroundMean(statMean, statVariance);

            StatsModifier statsModifier = modifierPairs[character.Job];
            characterStats *= statsModifier;

            character.Level = 1;
            character.Stats = characterStats;
            character.CurrentHP = character.Stats.HP;
            character.CurrentMP = character.Stats.MP;
        }
    }
}