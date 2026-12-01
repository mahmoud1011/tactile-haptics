#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace TactileFoundry.Haptics
{
    internal sealed class IOSHapticsBackend : IHapticBackend
    {
        [DllImport("__Internal")] private static extern int TFH_Play(int preset);
        [DllImport("__Internal")] private static extern void TFH_Suspend();
        [DllImport("__Internal")] private static extern void TFH_Resume();
        public HapticCapabilities Capabilities => new HapticCapabilities("iOS UIKit (experimental)",
            HapticAvailability.Unknown, false, false, true);
        public HapticResult Play(HapticPreset preset) => (HapticResult)TFH_Play((int)preset);
        public void Suspend() => TFH_Suspend();
        public void Resume() => TFH_Resume();
        public void Dispose() => TFH_Suspend();
    }
}
#endif
