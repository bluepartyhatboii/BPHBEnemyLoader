using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyOverworld
    {
        public string? sceneName;
        public UnityEngine.Vector3 position;
        public UnityEngine.Quaternion rotation;
        public string? idleAnimName;
        public List<UnityEngine.Vector3> patrolPositions;

        public string? attackAnimName;
        public string? footstepSoundName;
        public string? punchSoundName;
        public string? awareSoundName;
        public bool leapOnPunch;


        internal EnemyOverworld(string sceneName, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, string idleAnimName, List<UnityEngine.Vector3> patrolPositions, string attackAnimName, string footstepSoundName, string punchSoundName, string awareSoundName, bool leapOnPunch)
        {
            this.sceneName = sceneName;
            this.position = position;
            this.rotation = rotation;
            this.idleAnimName = idleAnimName;
            this.patrolPositions = patrolPositions;
            this.attackAnimName = attackAnimName;
            this.footstepSoundName = footstepSoundName;
            this.punchSoundName = punchSoundName;
            this.awareSoundName = awareSoundName;
            this.leapOnPunch = leapOnPunch;
        }
    }
}
