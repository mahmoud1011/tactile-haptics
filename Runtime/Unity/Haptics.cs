using System;
using System.Threading;
using UnityEngine;

namespace TactileFoundry.Haptics
{
    /// <summary>Main-thread-only native presets. Dispatched does not confirm motor response.</summary>
    public static class Haptics
    {
        private static HapticRouter router;
        private static HapticsLifecycle lifecycle;
        private static int mainThread;
        private static bool quitting;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            router?.Dispose();
            router = null;
            if (lifecycle != null) UnityEngine.Object.Destroy(lifecycle.gameObject);
            lifecycle = null;
            mainThread = Thread.CurrentThread.ManagedThreadId;
            quitting = false;
        }

        public static bool Enabled { get => Router.Enabled; set => Router.Enabled = value; }
        /// <summary>Minimum seconds between successful dispatches; default 0.04, zero disables limiting.</summary>
        public static double MinimumInterval { get => Router.MinimumInterval; set => Router.MinimumInterval = value; }
        public static HapticCapabilities Capabilities => Router.Capabilities;
        public static HapticDiagnostics Diagnostics => Router.Diagnostics;
        public static HapticResult Play(HapticPreset preset) => Router.Play(preset);

        private static HapticRouter Router
        {
            get
            {
                if (mainThread == 0 || Thread.CurrentThread.ManagedThreadId != mainThread)
                    throw new InvalidOperationException("Use Haptics on Unity's main thread during Play Mode.");
                if (router != null) return router;
                if (!Application.isPlaying || quitting)
                    throw new InvalidOperationException("Haptics requires an active Play Mode session.");
                router = new HapticRouter(CreateBackend(), new StopwatchClock());
                var host = new GameObject("TactileHapticsLifecycle");
                lifecycle = host.AddComponent<HapticsLifecycle>();
                UnityEngine.Object.DontDestroyOnLoad(host);
                return router;
            }
        }

        private static IHapticBackend CreateBackend()
        {
#if UNITY_EDITOR
            return new SimulatedBackend();
#elif UNITY_ANDROID
            return new AndroidHapticsBackend();
#elif UNITY_IOS
            return new IOSHapticsBackend();
#else
            return new UnavailableBackend();
#endif
        }

        internal static void Suspend() => router?.Suspend();
        internal static void Resume() => router?.Resume();
        internal static void Shutdown()
        {
            quitting = true;
            router?.Dispose();
        }

        // Runtime-safe simulation; the Editor UI depends on this assembly, never vice versa.
        private sealed class SimulatedBackend : IHapticBackend
        {
            public HapticCapabilities Capabilities => new HapticCapabilities("Editor simulation",
                HapticAvailability.Unavailable, false, true);
            public HapticResult Play(HapticPreset preset) => HapticResult.Simulated;
            public void Suspend() { }
            public void Resume() { }
            public void Dispose() { }
        }

        private sealed class UnavailableBackend : IHapticBackend
        {
            public HapticCapabilities Capabilities => new HapticCapabilities("Unsupported platform",
                HapticAvailability.Unavailable, false);
            public HapticResult Play(HapticPreset preset) => HapticResult.Unavailable;
            public void Suspend() { }
            public void Resume() { }
            public void Dispose() { }
        }
    }
}
