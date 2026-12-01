using System;
using UnityEngine;

namespace TactileFoundry.Haptics.Samples
{
    /// <summary>Small gameplay loop independent of the sample's UI.</summary>
    public sealed class TargetGame : MonoBehaviour
    {
        public int Score { get; private set; }
        public int Goal => 10;
        public bool Complete => Score >= Goal;
        public event Action Changed;
        public event Action<bool> Feedback;
        public void Hit()
        {
            if (Complete) return;
            Score++;
            Haptics.Play(Complete ? HapticPreset.Success : Score % 3 == 0 ? HapticPreset.MediumImpact : HapticPreset.LightImpact);
            Feedback?.Invoke(true);
            Changed?.Invoke();
        }
        public void Miss()
        {
            if (Complete) return;
            Haptics.Play(HapticPreset.Warning);
            Feedback?.Invoke(false);
        }
        public void Restart()
        {
            Score = 0;
            Haptics.Play(HapticPreset.Selection);
            Changed?.Invoke();
        }
    }
}
