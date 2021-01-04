using System.Collections;
using UnityEngine;

namespace RPG2D.Battle
{
    public abstract class BattleCommand : MonoBehaviour
    {
        public abstract bool IsFinished { get; }

        public abstract IEnumerator Execute();
    }
}