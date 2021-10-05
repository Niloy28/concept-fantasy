using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D
{
    public class PlayerPersistence : MonoBehaviour
    {
        private void Awake()
        {
            PersistPlayerParty();
            SceneManager.sceneLoaded += SetupStartingPosition;
        }

        private void PersistPlayerParty()
        {
            if (FindObjectsOfType<PlayerPersistence>().Length == 1)
            {
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void SetupStartingPosition(Scene scene, LoadSceneMode mode)
        {
            transform.position = GameObject.FindGameObjectWithTag("Start").transform.position;
        }
    }
}