using System;
using UnityEngine;

namespace RPG2D.Battle
{
    public static class BattleEvent
    {
        public static event Action<PlayerUnit> OnAttackButtonPressed;
        public static event Action<BattleUnit> OnBattleUnitDown;

        public static void FireAttackButtonPressedEvent(PlayerUnit playerUnit)
        {
            OnAttackButtonPressed?.Invoke(playerUnit);
        }

        public static void FireBattleUnitDownEvent(BattleUnit battleUnit)
        {
            OnBattleUnitDown?.Invoke(battleUnit);
        }
    }
}