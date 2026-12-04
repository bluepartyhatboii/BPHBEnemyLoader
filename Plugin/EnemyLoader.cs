using BepInEx.Logging;
using BPHBEnemyLoader.Battle;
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
        BattleManager battleManager;

        public EnemyLoader()
        {
            EnemyLoaderAPI.onLoadEnemy += OnLoadEnemy;
        }

        public void OnLoadEnemy(Enemy enemy)
        {
            this.enemy = enemy;
        }
        public void StartBattle(ManualLogSource log)
        {
            battleManager = new BattleManager(log, enemy);
        }

        public void StartBattle(Enemy enemy)
        {
            //battleManager = new BattleManager(enemy);
        }
    }
}

