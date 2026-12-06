using BepInEx;
using BepInEx.Logging;
using BPHBEnemyLoader.EnemyData;
using BPHBEnemyLoader.Utils;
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
        private static extern short GetAsyncKeyState(int vKey); //for debugging, press keys to trigger whatever I want to test

#pragma warning disable IDE0051
        private void Awake()
        {
            Log = Logger;
            BPHBLogger.SetLogger(Log);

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
                Log.LogInfo(e.StackTrace);
            }

            Log.LogInfo($"{PluginName} initialized!");
        }

        private void Update()
        { 
            if ((GetAsyncKeyState(0x70) & 1) != 0) 
            {
                Log.LogInfo("F1 key pressed!");
                PlayerController playerController = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
                Log.LogInfo(playerController.cam.position);
            }
            if ((GetAsyncKeyState(0x71) & 1) != 0)
            {
                Log.LogInfo("F2 key pressed!");
                //loader?.StartBattleDebug(Log);
            }
            if ((GetAsyncKeyState(0x72) & 1) != 0)
            {
                Log.LogInfo("F3 key pressed!");
                //loader?.StartBattleDebug(Log);
            }
        }

        private void OnDestroy()
        {
            Harmony?.UnpatchSelf();

            Log.LogInfo($"{PluginName} unloaded.");
        }
    }
}

