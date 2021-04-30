using RPG2D.Battle;

namespace RPG2D.AI
{
    public static class EnemyActionEvaluator
    {
        public static float GetReward(PlayerUnit playerUnit, int damageByEnemy)
        {
            return (float)damageByEnemy / playerUnit.CurrentHP;
        }
    }
}