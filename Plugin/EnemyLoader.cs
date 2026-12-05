using BepInEx.Logging;
using BPHBEnemyLoader.Battle;
using BPHBEnemyLoader.EnemyData;
using BPHBEnemyLoader.Overworld;
using BPHBEnemyLoader.Utils;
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
        EnemyOverworldManager overworldManager;

        public EnemyLoader()
        {
            EnemyLoaderAPI.onLoadEnemy += OnLoadEnemy;
            overworldManager = new EnemyOverworldManager();
        }

        public void OnLoadEnemy(Enemy enemy)
        {
            BPHBLogger.Log("Adding enemy: " + enemy);
            this.enemy = enemy;
            overworldManager.AddEnemy(enemy);
        }


        public void StartBattle(ManualLogSource log)
        {
           // battleManager = new BattleManager(log, enemy);
        }

        public void StartBattle(Enemy enemy)
        {
            //battleManager = new BattleManager(enemy);
        }
    }
}

