using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Text;

namespace BPHBEnemyLoader.Builders
{
    public class EnemyBuilder
    {
        private const int defaultValue = 99999;
        private int level = defaultValue;
        private int health = defaultValue;
        private EnemyCum cum;
        private EnemyPrefab prefab;
        private EnemyOverworld overworld;


        public Enemy Create()
        {
            if(null == cum)
            {
                throw new Exception("Cum is not defined");
            }
            if(null == prefab)
            {
                throw new Exception("Prefab is not defined");
            }
            if (null == overworld)
            {
                throw new Exception("Overworld is not defined");
            }
            return new Enemy(level, health, cum, prefab, overworld);
        }

        public EnemyBuilder SetOverworld(EnemyOverworld enemyOverworld)
        {
            if(null == enemyOverworld)
            {
                throw new Exception("enemyOverworld not found");
            }
            this.overworld = enemyOverworld;
            return this;
        }

        public EnemyBuilder SetLevel(int level)
        {
            if(level < 0)
            {
                throw new ArgumentOutOfRangeException("Invalid level");
            }
            this.level = level;
            return this;
        }

        public EnemyBuilder Sethealth(int health)
        {
            if (health < 0)
            {
                throw new ArgumentOutOfRangeException("Invalid health");
            }
            this.health = health;
            return this;
        }

        public EnemyBuilder SetCum(EnemyCum cum)
        {
            this.cum = cum;
            return this;
        }

        public EnemyBuilder SetPrefab(EnemyPrefab prefab)
        {
            this.prefab = prefab;
            return this;
        }

    }
}
