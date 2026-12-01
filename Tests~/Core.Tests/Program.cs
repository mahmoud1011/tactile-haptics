using System;
using TactileFoundry.Haptics;

internal static class Program
{
    private static int passed;
    private sealed class Clock : IMonotonicClock { public double Now; public double Seconds => Now; }
    private sealed class Backend : IHapticBackend
    {
        public int Plays, Suspends, Resumes, Disposals;
        public bool Throws, StopThrows, CapabilitiesThrow;
        public HapticPreset Last;
        public HapticResult Result = HapticResult.Dispatched;
        public HapticCapabilities Capabilities => CapabilitiesThrow ? throw new Exception("capabilities failed") :
            new HapticCapabilities("Fake", HapticAvailability.Available, true);
        public HapticResult Play(HapticPreset preset)
        {
            Plays++; Last = preset;
            if (Throws) throw new Exception("native failed");
            return Result;
        }
        public void Suspend() { Suspends++; if (StopThrows) throw new Exception("stop failed"); }
        public void Resume() { Resumes++; }
        public void Dispose() { Disposals++; }
    }
    private static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception("FAIL: " + name);
        passed++;
    }
    private static void Reject(Action action, string name)
    {
        try { action(); } catch (ArgumentOutOfRangeException) { passed++; return; }
        throw new Exception("FAIL: " + name);
    }
    public static int Main()
    {
        var clock = new Clock(); var backend = new Backend();
        var router = new HapticRouter(backend, clock);
        Check(!router.Diagnostics.HasCommand && router.Enabled && router.MinimumInterval == 0.04, "initial state");
        Check(router.Play(HapticPreset.Selection) == HapticResult.Dispatched && backend.Last == HapticPreset.Selection, "first command");
        Check(router.Play(HapticPreset.Error) == HapticResult.RateLimited && backend.Plays == 1, "spam blocked");
        clock.Now = 0.04;
        Check(router.Play(HapticPreset.HeavyImpact) == HapticResult.Dispatched, "exact interval boundary");
        router.MinimumInterval = 0;
        for (int i = 0; i < 7; i++) {
            Check(router.Play((HapticPreset)i) == HapticResult.Dispatched && (int)backend.Last == i, "preset ABI " + i);
        }
        router.Enabled = false;
        Check(backend.Suspends == 1 && router.Play(HapticPreset.Success) == HapticResult.Disabled, "disable cancels");
        router.Enabled = false; Check(backend.Suspends == 1, "disable idempotent");
        router.Enabled = true; Check(backend.Resumes == 1, "enable resumes");
        router.Suspend(); router.Suspend();
        Check(router.Play(HapticPreset.Selection) == HapticResult.Disabled && backend.Suspends == 2, "background blocked");
        router.Enabled = false; router.Resume();
        Check(backend.Resumes == 1, "resume respects user disabled state");
        router.Enabled = true;
        backend.Throws = true;
        Check(router.Play(HapticPreset.Error) == HapticResult.BackendFailure && router.Diagnostics.LastError == "native failed", "native error contained");
        backend.Throws = false; backend.Result = HapticResult.Unavailable;
        router.MinimumInterval = 0.04; clock.Now = 1;
        Check(router.Play(HapticPreset.Selection) == HapticResult.Unavailable, "unsupported device");
        backend.Result = HapticResult.Dispatched;
        Check(router.Play(HapticPreset.Selection) == HapticResult.Dispatched, "failed request does not consume interval");
        clock.Now = 1.5; backend.Result = HapticResult.Disabled;
        Check(router.Play(HapticPreset.Selection) == HapticResult.Disabled, "native inactive state is preserved");
        backend.Result = (HapticResult)99;
        Check(router.Play(HapticPreset.Selection) == HapticResult.BackendFailure, "invalid native status is rejected");
        backend.Result = HapticResult.Dispatched;
        Check(router.Play(HapticPreset.Selection) == HapticResult.Dispatched, "native rejection does not consume interval");
        clock.Now = 2; backend.Result = HapticResult.Simulated;
        Check(router.Play(HapticPreset.Selection) == HapticResult.Simulated && router.Play(HapticPreset.Selection) == HapticResult.RateLimited, "simulation rate limited");
        Check(router.Diagnostics.CommandCount > 10 && router.Diagnostics.TimestampSeconds == 2, "diagnostics");
        Reject(() => router.MinimumInterval = double.NaN, "NaN interval");
        Reject(() => router.MinimumInterval = double.PositiveInfinity, "infinite interval");
        Reject(() => router.MinimumInterval = -1, "negative interval");
        Reject(() => router.Play((HapticPreset)7), "invalid preset");
        backend.CapabilitiesThrow = true;
        Check(router.Capabilities.Availability == HapticAvailability.Unavailable, "capability failure contained");
        backend.StopThrows = true; router.Dispose(); router.Dispose();
        Check(backend.Disposals == 1 && router.Play(HapticPreset.Selection) == HapticResult.Disabled, "dispose safe and idempotent");
        var fresh = new HapticRouter(new Backend(), clock);
        Check(fresh.Enabled && fresh.MinimumInterval == 0.04 && !fresh.Diagnostics.HasCommand &&
            fresh.Play(HapticPreset.Selection) == HapticResult.Dispatched, "fresh lifecycle resets routing state");
        Console.WriteLine("Core policy: " + passed + " checks passed.");
        return 0;
    }
}
