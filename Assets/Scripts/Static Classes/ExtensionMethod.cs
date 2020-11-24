using UnityEngine;

public static class ExtensionMethod
{
    public static int RandomAroundMean(this Random random, int mean, int variance)
    {
        return mean + Random.Range(-variance, variance + 1);
    }

    public static float RandomAroundMean(this Random random, float mean, float variance)
    {
        return mean + Random.Range(-variance, variance + 1);
    }
}