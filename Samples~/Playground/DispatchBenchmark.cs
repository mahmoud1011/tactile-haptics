using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace TactileFoundry.Haptics.Samples
{
    /// <summary>Opt-in, frame-spaced dispatch measurement. Does not measure motor onset.</summary>
    public sealed class DispatchBenchmark : MonoBehaviour
    {
        private const int Warmups = 10;
        private const int Samples = 60;
        private bool running;
        private double savedInterval;
        public string Status { get; private set; } = "Dispatch benchmark idle.";

        public void Begin()
        {
            if (!running) StartCoroutine(Capture());
        }

        private IEnumerator Capture()
        {
            if (!Haptics.Enabled) { Status = "Enable haptics before measuring."; yield break; }
            running = true;
            savedInterval = Haptics.MinimumInterval;
            Haptics.MinimumInterval = 0;
            var micros = new double[Samples];
            var results = new HapticResult[Samples];
            var spacing = new WaitForSecondsRealtime(0.15f);
            try
            {
                for (int i = 0; i < Warmups; i++)
                {
                    Haptics.Play(HapticPreset.MediumImpact);
                    yield return spacing;
                }
                for (int i = 0; i < Samples; i++)
                {
                    Status = $"Dispatch benchmark {i + 1}/{Samples} — software time only.";
                    long before = Stopwatch.GetTimestamp();
                    results[i] = Haptics.Play(HapticPreset.MediumImpact);
                    long after = Stopwatch.GetTimestamp();
                    micros[i] = (after - before) * (1000000.0 / Stopwatch.Frequency);
                    yield return spacing;
                }
                var csv = new StringBuilder("# Software dispatch time; NOT motor onset latency.\n");
                csv.AppendLine("# Unity=" + Application.unityVersion + "; OS=" + SystemInfo.operatingSystem + "; device=" + SystemInfo.deviceModel);
                csv.AppendLine("# Backend=" + Haptics.Capabilities.Backend + "; record commit, build flags and profiler state separately.");
                csv.AppendLine("sample,result,microseconds");
                for (int i = 0; i < Samples; i++)
                    csv.Append(i).Append(',').Append(results[i]).Append(',').Append(micros[i].ToString("F3", CultureInfo.InvariantCulture)).Append('\n');
                string destination = Path.Combine(Application.persistentDataPath, "tactile-dispatch-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".csv");
                try { File.WriteAllText(destination, csv.ToString()); Status = "Saved software timings: " + destination; }
                catch (Exception error) { Status = "Could not save timings: " + error.Message; }
            }
            finally
            {
                Haptics.MinimumInterval = savedInterval;
                running = false;
            }
        }

        private void OnDisable()
        {
            if (!running) return;
            StopAllCoroutines();
            Haptics.MinimumInterval = savedInterval;
            running = false;
            Status = "Benchmark cancelled.";
        }
    }
}
