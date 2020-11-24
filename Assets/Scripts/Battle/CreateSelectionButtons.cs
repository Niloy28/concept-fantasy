using RPG2D.Enemy;
using UnityEngine;

namespace RPG2D.Battle
{
    public class CreateSelectionButtons : MonoBehaviour
    {
        [SerializeField] private GameObject selectionButtonTemplate;
        [SerializeField] private Vector2 characterOffset;

        private Camera mainCamera;

        private void Start()
        {
            mainCamera = Camera.main;
            AssignPlayerSelectionButtons();
            AssignEnemySelectionButtons();
        }

        private void AssignPlayerSelectionButtons()
        {
            foreach (var character in FindObjectsOfType<Character>())
            {
                GameObject buttonGO = Instantiate(selectionButtonTemplate, transform);
                buttonGO.name = character.CharacterName;

                Vector2 screenPoint = mainCamera.WorldToScreenPoint(character.transform.position) * mainCamera.aspect;
                screenPoint += characterOffset;
                buttonGO.GetComponent<RectTransform>().anchoredPosition = screenPoint;
            }
        }

        private void AssignEnemySelectionButtons()
        {
            foreach (var enemy in FindObjectsOfType<EnemyStats>())
            {
                GameObject buttonGO = Instantiate(selectionButtonTemplate, transform);
                buttonGO.name = enemy.name;

                buttonGO.GetComponent<RectTransform>().anchoredPosition = mainCamera.WorldToScreenPoint(enemy.transform.position) * mainCamera.aspect;
            }
        }
    }
}