using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D
{
    public class SceneStartPosition : MonoBehaviour, ISceneMoveable
    {
        public void ExecuteAfterSceneChange()
        {
            FindObjectOfType<PlayerPersistence>().gameObject.transform.position = transform.position;
        }

        public void MoveToScene(Scene scene)
        {
            SceneManager.MoveGameObjectToScene(gameObject, scene);
        }

        private void Start()
        {
            MoveToScene(SceneManager.GetSceneByName("Essentials"));
            ExecuteAfterSceneChange();
        }
    }
}