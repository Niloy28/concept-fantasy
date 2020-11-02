using UnityEngine;

namespace RPG2D.Battle
{
    public class PlayerCharacterBattleArrangement : MonoBehaviour
    {
        [SerializeField] private Transform[] locations;

        private Transform playerParty;

        private void Start()
        {
            CachePlayerParty();
            SetupPartyBattleFormation();
        }

        private void CachePlayerParty()
        {
            playerParty = FindObjectOfType<PlayerPersistence>().transform;
        }

        private void SetupPartyBattleFormation()
        {
            float columnXPos = GetPlayerColumnX();

            for (int i = 0; i < playerParty.childCount; i++)
            {
                Transform child = playerParty.GetChild(i);
                GameObject parent = new GameObject
                {
                    name = child.name
                };
                parent.transform.SetParent(gameObject.transform);
                parent.transform.position = new Vector2(columnXPos, locations[i].position.y);

                GameObject battleReadyCharacterGO = GenerateBattleReadyCharacter(child);

                battleReadyCharacterGO.transform.parent = parent.transform;
                battleReadyCharacterGO.transform.position = locations[i].position;
            }

            playerParty.gameObject.SetActive(false);
        }

        private GameObject GenerateBattleReadyCharacter(Transform character)
        {
            GameObject battleReadyCharacterGO = new GameObject
            {
                name = character.name
            };

            SetupCharacterData(character, battleReadyCharacterGO);
            SetupSpriteRenderer(battleReadyCharacterGO);
            SetupAnimator(battleReadyCharacterGO);

            return battleReadyCharacterGO;
        }

        private static void SetupCharacterData(Transform character, GameObject battleReadyCharacterGO)
        {
            Character characterRef = battleReadyCharacterGO.AddComponent<Character>();
            Character ogCharacter = character.GetComponent<Character>();

            characterRef.Stats = ogCharacter.Stats;
            characterRef.CurrentHP = ogCharacter.CurrentHP;
            characterRef.CurrentMP = ogCharacter.CurrentMP;
            characterRef.Equips = ogCharacter.Equips;
        }

        private static void SetupSpriteRenderer(GameObject battleReadyCharacterGO)
        {
            SpriteRenderer spriteRenderer = battleReadyCharacterGO.AddComponent<SpriteRenderer>();

            spriteRenderer.sortingLayerName = "Foreground";
        }

        private static void SetupAnimator(GameObject battleReadyCharacterGO)
        {
            Animator animator = battleReadyCharacterGO.AddComponent<Animator>();

            string battleAnimatorPath = string.Format("Animator/Battle/{0} Animator (Battle)", battleReadyCharacterGO.name);
            animator.runtimeAnimatorController = Resources.Load(battleAnimatorPath) as RuntimeAnimatorController;
        }

        private float GetPlayerColumnX()
        {
            float columnXPos = 0f;
            foreach (Transform transform in locations)
            {
                columnXPos += transform.position.x;
            }
            columnXPos /= locations.Length;

            return columnXPos;
        }
    }
}