using System;
using System.Collections;
using UnityEngine;

namespace RPG2D.Battle
{
    public static class BattleEvent
    {
        public static event Action OnBattleInitiated;
        public static event Action OnBattleLoopStarted;

        public static event Action<PlayerUnit> OnAttackButtonPressed;

        public static event Action<Transform, int> OnBattleUnitDamaged;

        public static void FireBattleInitiatedEvent()
        {
            OnBattleInitiated?.Invoke();
        }
        public static void FireBattleLoopStartEvent()
        {
            OnBattleLoopStarted?.Invoke();
        }

        public static void FireAttackButtonPressedEvent(PlayerUnit playerUnit)
        {
            OnAttackButtonPressed?.Invoke(playerUnit);
        }

        public static void FireBattleUnitDamagedEvent(Transform transform, int damage)
        {
            OnBattleUnitDamaged?.Invoke(transform, damage);
        }
    }
}