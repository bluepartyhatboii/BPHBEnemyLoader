using BepInEx.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BPHBEnemyLoader.Utils
{
    internal static class BPHBLogger
    {
        internal static ManualLogSource? logger;

        public static void SetLogger(ManualLogSource log)
        {
            logger = log;
        }

        public static void Log(string message)
        {
            logger?.LogInfo(message);
        }
    }
}
