using UnityEngine;

namespace RPG2D
{
    public class SceneChangeTrigger : MonoBehaviour
    {
        [SerializeField] private string transitionSceneName;
        
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                // show a prompt to execute a scene change
                Input.InputManager.Instance.EnableSceneChangeInteraction(transitionSceneName);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                Input.InputManager.Instance.DisableSceneChangeInteraction();
            }
        }
    }
}