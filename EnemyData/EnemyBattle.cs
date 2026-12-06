using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyBattle
    {
        public EnemyAttackSequences attackSequences;

        public string gotHitAnimName;

        public EnemyBattle(EnemyAttackSequences attackSequences, string gotHitAnimName)
        {
            this.attackSequences = attackSequences;
            this.gotHitAnimName = gotHitAnimName;
        }

    }
}
