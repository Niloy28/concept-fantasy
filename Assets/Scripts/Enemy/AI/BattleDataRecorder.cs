using UnityEngine;

namespace RPG2D.AI
{
    public static class BattleDataRecorder
    {
        public static int CumulativeDamageDealt { get; set; }
        public static int CumulativeDamageTaken { get; set; }
        public static int CumulativeHealth { get; set; }

        public static float NormalizedDamageDealt {
            get {
                if (CumulativeDamageDealt == 0)
                {
                    return 0;
                }

                return CumulativeDamageDealt / Mathf.Ceil(Mathf.Log10(CumulativeDamageDealt));
            }
        }

        public static float NormalizedDamageTaken {
            get {
                if (CumulativeDamageTaken == 0)
                {
                    return 0;
                }

                return CumulativeDamageTaken / Mathf.Ceil(Mathf.Log10(CumulativeDamageTaken));
            }
        }

        public static float AvgMaxHealth => CumulativeHealth / 4;

        public static void ResetValues()
        {
            CumulativeDamageDealt = 0;
            CumulativeDamageTaken = 0;
            CumulativeHealth = 0;
        }
    }
}