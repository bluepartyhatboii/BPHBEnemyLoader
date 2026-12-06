using BPHBEnemyLoader.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyPrefab
    {
        public GameObject prefab;

        public EnemyPrefab(AssetBundle bundle, string prefabName)
        {

            if (prefabName == null)
            {
                throw new Exception("Prefab in bundle not defined");
            }

  
            foreach (string name in bundle.GetAllAssetNames())
            {
                BPHBLogger.Log($"Loading asset: {name}");
            }

            prefab = bundle.LoadAsset<GameObject>(prefabName);

            if (prefab == null)
            {
                throw new Exception("Could not find Prefab \"" + prefabName);
            }
        }
    }
}
