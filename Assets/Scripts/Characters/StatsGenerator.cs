using Newtonsoft.Json;
using UnityEngine;

namespace RPG2D
{
    public class StatsGenerator : MonoBehaviour
    {
        [Header("HP Only")]
        [SerializeField] private int hpMean = 40;
        [SerializeField] private int hpVariance = 5;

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

            Random random = new Random();
            characterStats.hp = random.RandomAroundMean(hpMean, hpVariance);
            characterStats.mp = random.RandomAroundMean(statMean, statVariance);
            characterStats.attack = random.RandomAroundMean(statMean, statVariance);
            characterStats.defense = random.RandomAroundMean(statMean, statVariance);
            characterStats.magic = random.RandomAroundMean(statMean, statVariance);
            characterStats.speed = random.RandomAroundMean(statMean, statVariance);
            characterStats.luck = random.RandomAroundMean(statMean, statVariance);

            StatsModifier statsModifier = modifierPairs[character.Job];
            characterStats *= statsModifier;

            character.Level = 1;
            character.Stats = characterStats;
            character.CurrentHP = character.Stats.HP;
            character.CurrentMP = character.Stats.MP;
        }
    }
}