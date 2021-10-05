using UnityEngine;

namespace RPG2D
{
    public class StartPosition : MonoBehaviour
    {
        private void Start()
        {
            FindObjectOfType<PlayerPersistence>().transform.position = transform.position;
        }
    }
}