using UnityEngine;

namespace RPG2D.Battle
{
    public class PlayerCharacterBattleArrangement : MonoBehaviour
    {
        public static bool isPlayerUnitSetupDone;

        [SerializeField] private GameObject playerUnitTemplate;
        [SerializeField] private Transform[] locations;

        private Transform playerParty;

        private void Start()
        {
            CachePlayerParty();
            SetupPartyBattleFormation();

            isPlayerUnitSetupDone = true;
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

                GameObject battleReadyCharacterGO = GenerateBattleReadyCharacter(child.GetComponent<Character>());

                battleReadyCharacterGO.tag = "Player";
                battleReadyCharacterGO.transform.parent = parent.transform;
                battleReadyCharacterGO.transform.position = locations[i].position;
            }

            playerParty.gameObject.SetActive(false);
        }

        private GameObject GenerateBattleReadyCharacter(Character character)
        {
            GameObject battleReadyCharacterGO = Instantiate(playerUnitTemplate);
            battleReadyCharacterGO.name = character.name;

            battleReadyCharacterGO.GetComponent<PlayerUnit>().SetupPlayerUnit(character);
            SetupAnimator(battleReadyCharacterGO);

            return battleReadyCharacterGO;
        }

        private static void SetupAnimator(GameObject battleReadyCharacterGO)
        {
            Animator animator = battleReadyCharacterGO.GetComponent<Animator>();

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