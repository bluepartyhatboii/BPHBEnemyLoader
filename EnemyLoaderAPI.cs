using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace BPHBEnemyLoader
{
    public static class EnemyLoaderAPI
    {
        internal static Action<Enemy> onLoadEnemy;

        public static void LoadEnemy(Enemy enemy)
        {
            onLoadEnemy?.Invoke(enemy);
        }

    }
}
