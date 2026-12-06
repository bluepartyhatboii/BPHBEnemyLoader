using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyBattle
    {
        public EnemyAttackSequences attackSequences;

        public string gotHitAnimName;
        public RuntimeAnimatorController luciAnimator;

        public EnemyBattle(EnemyAttackSequences attackSequences, string gotHitAnimName, RuntimeAnimatorController luciAnimator)
        {
            this.attackSequences = attackSequences;
            this.gotHitAnimName = gotHitAnimName;
            this.luciAnimator = luciAnimator;
        }

    }
}
