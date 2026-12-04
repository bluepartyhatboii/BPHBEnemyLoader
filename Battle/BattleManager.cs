using BepInEx.Logging;
using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BPHBEnemyLoader.Battle
{
    public class BattleManager
    {
        Enemy enemy;
        public BattleManager(ManualLogSource log, Enemy enemy)
        {
            this.enemy = enemy;
        }
    }
}
