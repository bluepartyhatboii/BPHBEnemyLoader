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
        public string? sceneName { get; private set; }
        public UnityEngine.Vector3 position { get; private set; }
        public UnityEngine.Quaternion rotation { get; private set; }
        public string? idleAnimName { get; private set; }
        public List<UnityEngine.Vector3> patrolPositions { get; private set; }

        internal EnemyOverworld(string sceneName, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, string idleAnimName, List<UnityEngine.Vector3> patrolPositions)
        {
            this.sceneName = sceneName;
            this.position = position;
            this.rotation = rotation;
            this.idleAnimName = idleAnimName;
            this.patrolPositions = patrolPositions;
        }
    }
}
