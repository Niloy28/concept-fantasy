using System;

namespace RPG2D.Battle
{
    public static class BattleEvent
    {
        public static event Action<PlayerUnit> OnPlayerUnitDamaged;
        public static event Action<PlayerUnit> OnAttackButtonPressed;
        public static event Action<PlayerUnit> OnDefendButtonPressed;

        public static event Action<PlayerUnit, SkillDataObject> OnSkillTargetSelection;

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

        public static void FireDefendButtonPressedEvent(PlayerUnit playerUnit)
        {
            OnDefendButtonPressed?.Invoke(playerUnit);
        }

        public static void FireSkillTargetSelectionEvent(PlayerUnit playerUnit, SkillDataObject skillData)
        {
            OnSkillTargetSelection?.Invoke(playerUnit, skillData);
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