namespace TactileFoundry.Haptics
{
    // Numeric IDs form the C#/Java/Objective-C ABI. Never reorder them.
    public enum HapticPreset
    {
        Selection = 0, LightImpact = 1, MediumImpact = 2, HeavyImpact = 3,
        Success = 4, Warning = 5, Error = 6
    }

    public enum HapticResult
    {
        Dispatched = 0, Disabled = 1, RateLimited = 2, Unavailable = 3,
        Simulated = 4, BackendFailure = 5
    }

    public enum HapticAvailability { Unavailable, Available, Unknown }

    /// <summary>Backend facts, not a guarantee that the user will feel feedback.</summary>
    public readonly struct HapticCapabilities
    {
        public string Backend { get; }
        public HapticAvailability Availability { get; }
        public bool CanCancel { get; }
        public bool IsSimulation { get; }
        public bool IsExperimental { get; }

        public HapticCapabilities(string backend, HapticAvailability availability,
            bool canCancel, bool isSimulation = false, bool isExperimental = false)
        {
            Backend = backend;
            Availability = availability;
            CanCancel = canCancel;
            IsSimulation = isSimulation;
            IsExperimental = isExperimental;
        }
    }

    public readonly struct HapticDiagnostics
    {
        public bool HasCommand { get; }
        public HapticPreset LastPreset { get; }
        public HapticResult LastResult { get; }
        public double TimestampSeconds { get; }
        public long CommandCount { get; }
        public string LastError { get; }

        internal HapticDiagnostics(HapticPreset preset, HapticResult result,
            double timestamp, long count, string error)
        {
            HasCommand = true;
            LastPreset = preset;
            LastResult = result;
            TimestampSeconds = timestamp;
            CommandCount = count;
            LastError = error;
        }
    }
}
