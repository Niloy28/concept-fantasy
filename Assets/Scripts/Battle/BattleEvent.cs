using System;
using UnityEngine;

namespace RPG2D.Battle
{
    public static class BattleEvent
    {
        public static event Action<PlayerUnit> OnPlayerUnitDamaged;
        public static event Action<PlayerUnit> OnAttackButtonPressed;
        public static event Action<BattleUnit> OnBattleUnitDown;

        public static event Action OnSpawnDataAvailable;
        public static event Action OnEnemySpawningDone;
        public static event Action OnBattleTrigger;
        public static event Action OnBattleDone;

        public static void FirePlayerUnitDamagedEvent(PlayerUnit playerUnit)
        {
            OnPlayerUnitDamaged?.Invoke(playerUnit);
        }

        public static void FireAttackButtonPressedEvent(PlayerUnit playerUnit)
        {
            OnAttackButtonPressed?.Invoke(playerUnit);
        }

        public static void FireBattleUnitDownEvent(BattleUnit battleUnit)
        {
            OnBattleUnitDown?.Invoke(battleUnit);
        }

        public static void FireSpawnDataAvailableEvent()
        {
            OnSpawnDataAvailable?.Invoke();
        }

        public static void FireEnemySpawningDoneEvent()
        {
            OnEnemySpawningDone?.Invoke();
        }

        public static void FireBattleTriggerEvent()
        {
            OnBattleTrigger?.Invoke();
        }

        public static void FireBattleDoneEvent()
        {
            OnBattleDone?.Invoke();
        }
    }
}