using System;
using HZ.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HZ.Client
{
    internal static class ClientStartup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyWindowsDefaultQuality()
        {
            if (Application.platform != RuntimePlatform.WindowsPlayer)
                return;

            // Standalone builds can start at the first included tier.
            int medium = Array.IndexOf(QualitySettings.names, "PC Medium");
            if (medium >= 0 && medium != QualitySettings.GetQualityLevel())
                QualitySettings.SetQualityLevel(medium, true);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ReportStartup()
        {
            FoundationLog.Info("Client",
                $"Scene={SceneManager.GetActiveScene().name} API={SystemInfo.graphicsDeviceType} GPU={SystemInfo.graphicsDeviceName} Quality={QualitySettings.names[QualitySettings.GetQualityLevel()]}");
        }
    }
}
