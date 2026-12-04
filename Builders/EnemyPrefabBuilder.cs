using BepInEx;
using BepInEx.Logging;
using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

using UnityEngine.Rendering;
namespace BPHBEnemyLoader.Builders
{
    public class EnemyPrefabBuilder
    {
        private string bundlePath;
        private string prefabName;
        public EnemyPrefab Create(ManualLogSource log)
        {
            if(bundlePath == null)
            {
                throw new Exception("Bundle path not defined");
            }
            if (prefabName == null)
            {
                throw new Exception("Prefab in bundle not defined");
            }
            string absPath = Path.Combine(BepInEx.Paths.PluginPath, bundlePath);
            AssetBundle bundle = AssetBundle.LoadFromFile(absPath);

            if (bundle == null )
            {
                throw new Exception("Could not find asset bundle: " +  bundlePath);
            }
            foreach (string name in bundle.GetAllAssetNames())
            {
                log.LogInfo($"Asset: {name}");
            }

            GameObject prefab = bundle.LoadAsset<GameObject>(prefabName);
            
            if (prefab == null)
            {
                throw new Exception("Could not find Prefab \"" + prefabName + "\" in " + bundlePath);
            }
            return new EnemyPrefab(prefab);
        }

        public EnemyPrefabBuilder SetAssetBundle(string path)
        {
            this.bundlePath = path;
            return this;
        }

        public EnemyPrefabBuilder SetPrefabName(string prefabName)
        {
            this.prefabName = prefabName;
            return this;
        }
    }
}
