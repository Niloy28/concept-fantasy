namespace RPG2D.RNG
{
    public static class RNGHelper
    {
        public static int RandomAroundMean(int mean, int variance)
        {
            return mean + UnityEngine.Random.Range(-variance, variance + 1);
        }

        public static float RandomAroundMean(float mean, float variance)
        {
            return mean + UnityEngine.Random.Range(-variance, variance + 1);
        }
    }
}