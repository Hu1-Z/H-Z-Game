using System;
using System.Collections;
using System.Globalization;
using HZ.Core;
using Unity.Profiling;
using UnityEngine;

namespace HZ.Client
{
    internal sealed class FrameDiagnostics : MonoBehaviour
    {
        private static readonly ProfilerMarker SampleFrame = new("HZ.FrameDiagnostics.Sample");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartIfRequested()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-hz-frame-sample") < 0)
                return;

            new GameObject(nameof(FrameDiagnostics)).AddComponent<FrameDiagnostics>();
        }

        private IEnumerator Start()
        {
            var endOfFrame = new WaitForEndOfFrame();
            double warmupEnd = Time.realtimeSinceStartupAsDouble + 2;
            do
            {
                yield return endOfFrame;
            }
            while (Time.realtimeSinceStartupAsDouble < warmupEnd);

            double start = Time.realtimeSinceStartupAsDouble;
            double end = start;
            int frames = 0;
            do
            {
                yield return endOfFrame;
                using (SampleFrame.Auto())
                {
                    frames++;
                    end = Time.realtimeSinceStartupAsDouble;
                }
            }
            while (end - start < 3);

            double elapsed = end - start;
            FoundationLog.Info("Performance", string.Format(CultureInfo.InvariantCulture,
                "Frames={0} Seconds={1:F3} MeanFps={2:F1} MeanFrameMs={3:F3}", frames, elapsed, frames / elapsed, 1000 * elapsed / frames));
            Application.Quit(0);
        }
    }
}
