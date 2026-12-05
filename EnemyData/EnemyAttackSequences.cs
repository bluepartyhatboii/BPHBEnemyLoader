using BPHBEnemyLoader.Battle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyAttackSequences
    {
        public Dictionary<EnemyBattleState, List<EnemyBattleAttack>> sequences;

        internal EnemyAttackSequences(Dictionary<EnemyBattleState, List<EnemyBattleAttack>> sequences)
        {
            this.sequences = sequences;
        }
    }
}
