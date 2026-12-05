using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;
using UnityEngine;

namespace BPHBEnemyLoader.EnemyData
{
    public class Enemy
    {
        public int level;
        public int health;
        public EnemyPrefab prefab;
        public EnemyOverworld overworld;
        public EnemyBattle battle;

        internal Enemy(int level, int health, EnemyPrefab prefab, EnemyOverworld overworld, EnemyBattle enemyBattle)
        {
            this.level = level;
            this.health = health;
            this.prefab = prefab;
            this.overworld = overworld;
            this.battle = enemyBattle;
        }
    }
}
