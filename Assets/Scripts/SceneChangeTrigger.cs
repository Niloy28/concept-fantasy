using UnityEngine;

namespace RPG2D
{
    public class SceneChangeTrigger : MonoBehaviour
    {
        [SerializeField] private string transitionSceneName;
        [SerializeField] private Canvas inteactionCanvas;
        
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                // show a prompt to execute a scene change
                inteactionCanvas.gameObject.SetActive(true);
                Input.InputManager.Instance.EnableSceneChangeInteraction(transitionSceneName);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                inteactionCanvas.gameObject.SetActive(false);
                Input.InputManager.Instance.DisableSceneChangeInteraction();
            }
        }
    }
}