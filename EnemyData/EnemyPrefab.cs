using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyPrefab
    {
        public GameObject prefab;

        internal EnemyPrefab(GameObject prefab)
        {
            this.prefab = prefab;
        }
    }
}
