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

        internal EnemyBattleAttack(EnemyBattleState source, EnemyBattleState target, float probability, bool isAllowedWhenPlayerVulnerable, bool isPriorityAttackWhenPlayerVulnerable, string name, 
                                    string animName, string battleLogActionText, int animSpeed, int duration, int lustDamagePerThrust, string cumAnimName, int cumDuration, bool grab)
        {
            this.source = source;
            this.target = target;
            this.probability = probability;
            this.isAllowedWhenPlayerVulnerable = isAllowedWhenPlayerVulnerable;
            this.isPriorityAttackWhenPlayerVulnerable = isPriorityAttackWhenPlayerVulnerable;
            this.name = name;
            this.animName = animName;
            this.battleLogActionText = battleLogActionText;
            this.animSpeed = animSpeed;
            this.duration = duration;
            this.lustDamagePerThrust = lustDamagePerThrust;
            this.cumAnimName = cumAnimName;
            this.cumDuration = cumDuration;
            this.grab = grab;
        }
    }
}
