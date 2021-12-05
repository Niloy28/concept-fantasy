using UnityEngine;

namespace RPG2D.Battle

{
    [CreateAssetMenu(fileName = "New Magic Data", menuName = "Data/Magic Data")]
    public class MagicDataObject : ScriptableObject
    {
        [SerializeField] private string magicName;
        [SerializeField] private MagicType magicType;
        [SerializeField] private int power;
        [SerializeField] private bool isSingleTarget;

        public string MagicName => magicName;
        public MagicType MagicType => magicType;
        public int Power => power;
        public bool IsSingleTarget => isSingleTarget;
    }
}