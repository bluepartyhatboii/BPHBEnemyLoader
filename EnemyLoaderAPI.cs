using BPHBEnemyLoader.EnemyData;
using BPHBEnemyLoader.Utils;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace BPHBEnemyLoader
{
    public static class EnemyLoaderAPI
    {
        internal static Action<Enemy>? onLoadEnemy;

        public static void LoadEnemy(Enemy enemy)
        {
            BPHBLogger.Log("Trying to load enenmy");
            onLoadEnemy?.Invoke(enemy);
        }

    }
}
