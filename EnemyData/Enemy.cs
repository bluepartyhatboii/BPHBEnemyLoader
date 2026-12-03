using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;
using UnityEngine;

namespace BPHBEnemyLoader.EnemyData
{
    public class Enemy
    {
        public int level { get; private set; }
        public int health { get; private set; }
        public EnemyCum cum { get; private set; }
        public EnemyPrefab prefab { get; private set; }

        internal Enemy(int level, int health, EnemyCum cum, EnemyPrefab prefab)
        {
            this.level = level;
            this.health = health;
            this.cum = cum;
            this.prefab = prefab;
        }
    }
}
