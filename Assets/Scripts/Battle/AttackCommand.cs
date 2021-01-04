using System.Collections;
using UnityEngine;

namespace RPG2D.Battle
{
    public class AttackCommand : BattleCommand
    {
        private bool isFinished;

        private BattleUnit initiator;
        private BattleUnit target;

        public AttackCommand(BattleUnit initiator, BattleUnit target)
        {
            this.initiator = initiator;
            this.target = target;
        }

        public override bool IsFinished => isFinished;

        public override IEnumerator Execute()
        {
            initiator.Attack(target);

            yield return new WaitForSecondsRealtime(1f);
            isFinished = true;
        }
    }
}