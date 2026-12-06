using BPHBEnemyLoader.Battle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyBattleAttack
    {
        public EnemyBattleState source;
        public EnemyBattleState target;
        public float probability;
        public bool isAllowedWhenPlayerVulnerable;
        public bool isPriorityAttackWhenPlayerVulnerable;
        public string name;
        public string animName;
        public string battleLogActionText;
        public int animSpeed;
        public int duration;
        public int lustDamagePerThrust;
        public string cumAnimName;
        public int cumDuration;
        public bool grab;

    }
}
