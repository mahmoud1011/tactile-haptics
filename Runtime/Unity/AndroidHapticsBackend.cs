#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;

namespace TactileFoundry.Haptics
{
    internal sealed class AndroidHapticsBackend : IHapticBackend
    {
        private AndroidJavaClass bridge;

        private AndroidJavaClass Bridge
        {
            get
            {
                if (bridge != null) return bridge;
                var candidate = new AndroidJavaClass("com.tactilefoundry.haptics.HapticsBridge");
                try
                {
                    using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
                        candidate.CallStatic("initialize", activity);
                    bridge = candidate;
                    return bridge;
                }
                catch { candidate.Dispose(); throw; }
            }
        }

        public HapticCapabilities Capabilities => new HapticCapabilities("Android Vibrator",
            Bridge.CallStatic<bool>("isAvailable") ? HapticAvailability.Available : HapticAvailability.Unavailable, true);
        public HapticResult Play(HapticPreset preset) => (HapticResult)Bridge.CallStatic<int>("play", (int)preset);
        public void Suspend() { bridge?.CallStatic("suspend"); }
        public void Resume() { bridge?.CallStatic("resume"); }
        public void Dispose() { bridge?.Dispose(); bridge = null; }
    }
}
#endif
