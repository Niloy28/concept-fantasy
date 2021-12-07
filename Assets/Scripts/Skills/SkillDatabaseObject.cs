using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG2D.Battle
{
    [CreateAssetMenu(fileName = "New Skill Database", menuName = "Database/Skill Database")]
    public class SkillDatabaseObject : ScriptableObject
    {
        [SerializeField] private List<SkillDataObject> skills;

        public List<SkillDataObject> Skills => skills;
    }
}