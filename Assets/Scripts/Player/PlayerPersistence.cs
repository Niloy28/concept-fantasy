using UnityEngine;

namespace RPG2D
{
    public class PlayerPersistence : MonoBehaviour
    {
        private void Awake()
        {
            PersistPlayerParty();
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
    }
}