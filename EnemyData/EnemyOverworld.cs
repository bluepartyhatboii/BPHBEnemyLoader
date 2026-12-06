using BPHBEnemyLoader.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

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
        public AudioClip[] footsteps;
        public string? punchSoundName;
        public string? awareSoundName;
        public bool leapOnPunch;


        public EnemyOverworld(AssetBundle bundle, string sceneName, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, string idleAnimName, List<UnityEngine.Vector3> patrolPositions, string attackAnimName, List<string> footstepsSoundName, string punchSoundName, string awareSoundName, bool leapOnPunch)
        {
            this.sceneName = sceneName;
            this.position = position;
            this.rotation = rotation;
            this.idleAnimName = idleAnimName;
            this.patrolPositions = patrolPositions;
            this.attackAnimName = attackAnimName;
            this.punchSoundName = punchSoundName;
            this.awareSoundName = awareSoundName;
            this.leapOnPunch = leapOnPunch;

            footsteps = new AudioClip[footstepsSoundName.Count];
            int i = 0;
            foreach(string audio in footstepsSoundName)
            {
                footsteps[i] = bundle.LoadAsset<AudioClip>(audio);
                
                if (null == footsteps[i])
                {
                    throw new Exception("Could not find footstep sound: " + audio);
                }
                i++;
            }

        }
    }
}
