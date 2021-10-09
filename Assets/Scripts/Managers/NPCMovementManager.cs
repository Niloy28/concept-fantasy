using UnityEngine;

namespace RPG2D.NPC
{
    public class NPCMovementManager : MonoBehaviour
    {
        private NPCMovement[] movements;

        public static NPCMovementManager Instance { get; private set; }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        private void Awake()
        {
            ImplementSingleton();
            movements = FindObjectsOfType<NPCMovement>();
        }

        public void EnableAllNPCMovement()
        {
            foreach (NPCMovement movement in movements)
            {
                movement.EnableMovement();
            }
        }

        public void DisableAllNPCMovement()
        {
            foreach (NPCMovement movement in movements)
            {
                movement.DisableMovement();
            }
        }
    }
}