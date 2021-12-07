using UnityEngine;

namespace RPG2D.Battle
{
    [CreateAssetMenu(fileName = "New Skill Data", menuName = "Data/Skill Data")]
    public class SkillDataObject : ScriptableObject
    {
        [SerializeField] private string skillName;
        [SerializeField] private SkillType skillType;
        [SerializeField] private int mpCost;
        [SerializeField] private int power;
        [SerializeField] private bool isSingleTarget;

        public string SkillName => skillName;
        public SkillType SkillType => skillType;
        public int MPCost => mpCost;
        public int Power => power;
        public bool IsSingleTarget => isSingleTarget;

        private void OnEnable()
        {
            skillName = name;
        }
    }
}