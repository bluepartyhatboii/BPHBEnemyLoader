using BepInEx.Logging;
using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Playables;

namespace BPHBEnemyLoader.Plugin
{
    internal class EnemyLoader
    {
        Enemy enemy;
        public EnemyLoader()
        {
            EnemyLoaderAPI.onLoadEnemy += OnLoadEnemy;
        }

        public void OnLoadEnemy(Enemy enemy)
        {
            this.enemy = enemy;
        }


        public void SpawnCharacter(ManualLogSource Log)
        {
            //tests
            PlayerController manager = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            UnityEngine.Vector3 pos = new UnityEngine.Vector3(0,0,0);
            if (manager != null)
            {
                Log.LogInfo("manager found");
                pos = manager.cam.position;
            }
            Log.LogInfo("spawning:");
            Log.LogInfo(enemy.prefab.prefab);
            Log.LogInfo("at: " + pos);
            //UnityEngine.Object.Instantiate(enemy.prefab.prefab, pos, UnityEngine.Quaternion.identity);

            var instance = UnityEngine.Object.Instantiate(
                enemy.prefab.prefab,
                pos,
                UnityEngine.Quaternion.identity
            );

            var animator = instance.GetComponent<Animator>();

            if (animator != null)
            {
                Log.LogInfo("animator");
                if (animator.runtimeAnimatorController != null)
                {
                    Log.LogInfo("animatorruntimecontroller");
                    foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                    {
                        Log.LogInfo($"Animation: {clip.name}");
                    }
                }
                animator.Play("idle");
            }
            else
            {
                Log.LogInfo("animator not found");
            }
        }
    }
}

