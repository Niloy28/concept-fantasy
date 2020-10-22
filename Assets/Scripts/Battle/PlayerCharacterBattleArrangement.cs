using UnityEngine;

namespace RPG2D.Battle
{
    public class PlayerCharacterBattleArrangement : MonoBehaviour
    {
        [SerializeField] private Transform playerParty;
        [SerializeField] private Transform[] locations;

        private void Start()
        {
            SetupPartyBattleFormation();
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

                GameObject copy = Instantiate(child.gameObject, parent.transform);
                copy.transform.position = locations[i].position;
            }

            playerParty.gameObject.SetActive(false);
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