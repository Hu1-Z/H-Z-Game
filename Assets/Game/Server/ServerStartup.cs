using HZ.Core;
using UnityEngine;

namespace HZ.Server
{
    internal static class ServerStartup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ReportStartup()
        {
            FoundationLog.Info("Server", $"Version={Application.version} Platform={Application.platform}");
        }
    }
}
