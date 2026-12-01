using UnityEngine;

namespace TactileFoundry.Haptics
{
    [AddComponentMenu("")]
    internal sealed class HapticsLifecycle : MonoBehaviour
    {
        private bool paused;
        private bool focused = true;
        private void OnApplicationPause(bool value) { paused = value; UpdateState(); }
        private void OnApplicationFocus(bool value) { focused = value; UpdateState(); }
        private void UpdateState()
        {
            if (paused || !focused) Haptics.Suspend(); else Haptics.Resume();
        }
        private void OnApplicationQuit() => Haptics.Shutdown();
    }
}
