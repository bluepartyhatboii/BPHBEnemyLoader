using BepInEx;
using BepInEx.Logging;
using BPHBEnemyLoader.Builders;
using BPHBEnemyLoader.EnemyData;
using HarmonyLib;
using System.Runtime.InteropServices;
using UnityEngine;

namespace BPHBEnemyLoader.Plugin
{

    [BepInPlugin(PluginGuid,PluginName,PluginVersion)]
    public class EnemyLoaderPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.bphb.enemyloader";
        public const string PluginName = "BPHBEnemyLoader";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;
        internal static Harmony Harmony;

        internal EnemyLoader loader;

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

#pragma warning disable IDE0051
        private void Awake()
        {
            Log = Logger;

            Log.LogInfo($"{PluginName} initializing...");

            Harmony = new Harmony(PluginGuid);
            Harmony.PatchAll();

            try
            {
                loader = new EnemyLoader();
            }
            catch (Exception e)
            {
                Log.LogInfo(e.Message);
            }

            Log.LogInfo($"{PluginName} initialized!");
        }

        private void Update()
        {
            if ((GetAsyncKeyState(0x78) & 1) != 0)
            {
                Log.LogInfo("F9 key pressed!");
                loader?.SpawnCharacter(Log);
            }
        }

        private void OnDestroy()
        {
            Harmony?.UnpatchSelf();

            Log.LogInfo($"{PluginName} unloaded.");
        }
    }
}

