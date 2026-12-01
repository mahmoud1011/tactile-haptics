using System;
using System.Diagnostics;

namespace TactileFoundry.Haptics
{
    internal interface IHapticBackend : IDisposable
    {
        HapticCapabilities Capabilities { get; }
        HapticResult Play(HapticPreset preset);
        void Suspend();
        void Resume();
    }

    internal interface IMonotonicClock { double Seconds { get; } }

    internal sealed class StopwatchClock : IMonotonicClock
    {
        public double Seconds => (double)Stopwatch.GetTimestamp() / Stopwatch.Frequency;
    }

    internal sealed class HapticRouter : IDisposable
    {
        private readonly IHapticBackend backend;
        private readonly IMonotonicClock clock;
        private bool enabled = true;
        private bool suspended;
        private bool disposed;
        private double minimumInterval = 0.04;
        private double lastDispatch = double.NegativeInfinity;
        private long commands;
        private string lastError;

        internal HapticRouter(IHapticBackend backend, IMonotonicClock clock)
        {
            this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        internal HapticCapabilities Capabilities
        {
            get
            {
                try { return backend.Capabilities; }
                catch (Exception error)
                {
                    lastError = error.Message;
                    return new HapticCapabilities("Failed", HapticAvailability.Unavailable, false);
                }
            }
        }

        internal HapticDiagnostics Diagnostics { get; private set; }
        internal bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value) return;
                enabled = value;
                if (!value) SafeSuspend();
                else if (!suspended && !disposed) SafeResume();
            }
        }

        internal double MinimumInterval
        {
            get => minimumInterval;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Use finite, non-negative seconds.");
                minimumInterval = value;
            }
        }

        internal HapticResult Play(HapticPreset preset)
        {
            if ((int)preset < 0 || (int)preset > 6)
                throw new ArgumentOutOfRangeException(nameof(preset));
            double now = clock.Seconds;
            lastError = null;
            HapticResult result;
            if (disposed || !enabled || suspended) result = HapticResult.Disabled;
            else if (now - lastDispatch < minimumInterval) result = HapticResult.RateLimited;
            else
            {
                try
                {
                    result = backend.Play(preset);
                    if (result != HapticResult.Dispatched && result != HapticResult.Simulated && result != HapticResult.Disabled &&
                        result != HapticResult.Unavailable && result != HapticResult.BackendFailure)
                        result = HapticResult.BackendFailure;
                    if (result == HapticResult.Dispatched || result == HapticResult.Simulated)
                        lastDispatch = now;
                }
                catch (Exception error)
                {
                    lastError = error.Message;
                    result = HapticResult.BackendFailure;
                }
            }
            Diagnostics = new HapticDiagnostics(preset, result, now, ++commands, lastError);
            return result;
        }

        internal void Suspend()
        {
            if (disposed || suspended) return;
            suspended = true;
            SafeSuspend();
        }

        internal void Resume()
        {
            if (disposed || !suspended) return;
            suspended = false;
            if (enabled) SafeResume();
        }

        private void SafeSuspend()
        {
            try { backend.Suspend(); } catch (Exception error) { lastError = error.Message; }
        }

        private void SafeResume()
        {
            try { backend.Resume(); } catch (Exception error) { lastError = error.Message; }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            SafeSuspend();
            try { backend.Dispose(); } catch (Exception error) { lastError = error.Message; }
        }
    }
}
