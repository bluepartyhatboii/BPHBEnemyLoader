using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace BPHBEnemyLoader.Builders
{
    public class EnemyOverworldBuilder
    {

        public string? sceneName { get; private set; }
        public UnityEngine.Vector3 position { get; private set; }
        public UnityEngine.Quaternion rotation { get; private set; }
        public string? idleAnimName { get; private set; }
        public List<UnityEngine.Vector3>? patrolPositions { get; private set; }
        public string? attackAnimName { get; private set; }
        public string? footstepSoundName { get; private set; }
        public string? punchSoundName { get; private set; }
        public string? awareSoundName { get; private set; }
        public bool leapOnPunch { get; private set; }

        public EnemyOverworld Create()
        {
            if (null == idleAnimName)
            {
                throw new Exception("idleAnimName not set");
            }
            if (null == sceneName)
            {
                throw new Exception("sceneName not set");
            }
            if (null == attackAnimName)
            {
                throw new Exception("attackAnimName not set");
            }

            if (null == patrolPositions)
            {
                throw new Exception("patrolPosition not set");
            }
            if (null == footstepSoundName)
            {
                throw new Exception("footstepSoundName not set");
            }
            if (null == awareSoundName)
            {
                throw new Exception("awareSoundName not set");
            }
            if (null == punchSoundName)
            {
                throw new Exception("punchSoundName not set");
            }

            return new EnemyOverworld(sceneName, position, rotation, idleAnimName, patrolPositions, attackAnimName, footstepSoundName, punchSoundName, awareSoundName, leapOnPunch);
        }

        public EnemyOverworldBuilder SetAttackAnimName(string attackAnimName)
        {
            this.attackAnimName = attackAnimName;
            return this;
        }
        public EnemyOverworldBuilder SetPatrolPositions(List<UnityEngine.Vector3> patrolPositions)
        {
            this.patrolPositions = patrolPositions;
            return this;
        }
        public EnemyOverworldBuilder SetfootstepSoundName(string footstepSoundName)
        {
            this.footstepSoundName = footstepSoundName;
            return this;
        }
        public EnemyOverworldBuilder SetPunchSoundName(string punchSoundName)
        {
            this.punchSoundName = punchSoundName;
            return this;
        }

        public EnemyOverworldBuilder SetawareSoundName(string awareSoundName)
        {
            this.awareSoundName = awareSoundName;
            return this;
        }

        public EnemyOverworldBuilder SetLeapOnPunch(bool LeapOnPunch)
        {
            this.leapOnPunch = LeapOnPunch;
            return this;
        }

        public EnemyOverworldBuilder SetSceneName(string sceneName)
        {
            this.sceneName = sceneName;
            return this;
        }

        public EnemyOverworldBuilder SetPosition(UnityEngine.Vector3 position)
        {
            this.position = position;
            return this;
        }

        public EnemyOverworldBuilder SetRotation(UnityEngine.Quaternion rotation)
        {
            this.rotation = rotation;
            return this;
        }

        public EnemyOverworldBuilder SetIdleAnimName(string idleAnimName)
        {
            this.idleAnimName = idleAnimName;
            return this;
        }
    }
}
