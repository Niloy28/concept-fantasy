using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D
{
    public class CameraBoundary : MonoBehaviour, ISceneMoveable
    {
        public void ExecuteAfterSceneChange()
        {
            FindObjectOfType<CinemachineConfiner>().m_BoundingShape2D = GetComponent<Collider2D>();
        }

        public void MoveToScene(Scene scene)
        {
            SceneManager.MoveGameObjectToScene(gameObject, scene);
        }

        private void Start()
        {
            MoveToScene(SceneManager.GetSceneByName("Essentials"));
            ExecuteAfterSceneChange();
            Debug.Log(SceneManager.GetActiveScene().name);
        }
    }
}