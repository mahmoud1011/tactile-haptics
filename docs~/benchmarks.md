# Benchmark protocol

**No device measurements have been collected.** There is no zero-allocation or
physical-latency claim. Core policy and bridge overhead are different measurements.

The Playground's **Measure dispatch time** button provides an opt-in capture:
10 warm-up calls, 60 samples spaced at 150 ms, raw CSV written to persistentDataPath.
It temporarily disables rate limiting, then restores it. Review each sample's result
before calculating statistics. Editor captures are simulation, not native benchmarks.

On the real Android player, record model/OS, Unity patch, scripting backend,
development/release flags, profiler attachment, package commit and system settings.
Warm the backend and each preset before recording. Disable logging during capture.

For dispatch time, surround the synchronous C# Play call with Stopwatch timestamps,
store samples in a preallocated buffer, and report median/p95 plus raw samples.
Record results alongside durations; exclude rate-limited/disabled calls from the
successful-dispatch distribution and report them separately. Restore MinimumInterval
after testing. Spread physical dispatches over frames with conservative spacing;
do not issue 1,000 motor requests in one frame. Use a fake backend for router-only runs.

Measure managed allocations using Unity Profiler/ProfilerRecorder after warm-up,
including JNI wrappers and backend work. Separate capture overhead from playback.
Publish observed bytes per call, including nonzero results. This does not measure
Java/Objective-C allocations or energy use.

True physical onset needs an external sensor and synchronized acquisition. Stopwatch
around a JNI call does not provide it. Do not rename software dispatch time as
end-to-end haptic latency. A screen recording is demo evidence, not a latency instrument.
