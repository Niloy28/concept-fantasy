using UnityEngine;

namespace RPG2D.Battle
{
    public class BattleEventManager : MonoBehaviour
    {
        public static BattleEventManager Instance { get; private set; }

        public BattleState BattleState { get; set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            BattleEvent.FireBattleInitiatedEvent();
            BattleEvent.FireBattleLoopStartEvent();
        }
    }
}