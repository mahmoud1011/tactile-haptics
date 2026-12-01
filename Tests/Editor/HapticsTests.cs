using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace TactileFoundry.Haptics.Tests
{
    public sealed class HapticsTests
    {
        [UnityTest]
        public IEnumerator EditorUsesSimulationAndResetsAcrossSessions()
        {
            yield return new EnterPlayMode();
            Assert.That(Haptics.Capabilities.IsSimulation, Is.True);
            Assert.That(Haptics.Play(HapticPreset.Success), Is.EqualTo(HapticResult.Simulated));
            Assert.That(Haptics.Diagnostics.LastPreset, Is.EqualTo(HapticPreset.Success));
            Haptics.MinimumInterval = 10;
            Assert.That(Haptics.Play(HapticPreset.Selection), Is.EqualTo(HapticResult.RateLimited));
            Haptics.Enabled = false;
            Assert.That(Haptics.Play(HapticPreset.Selection), Is.EqualTo(HapticResult.Disabled));
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            Assert.That(Haptics.Enabled, Is.True);
            Assert.That(Haptics.MinimumInterval, Is.EqualTo(0.04));
            Assert.That(Haptics.Diagnostics.HasCommand, Is.False);
            yield return new ExitPlayMode();
        }

        [Test]
        public void RuntimeAssembliesDoNotReferenceUnityEditor()
        {
            foreach (AssemblyName reference in typeof(Haptics).Assembly.GetReferencedAssemblies())
                Assert.That(reference.Name.StartsWith("UnityEditor"), Is.False);
            foreach (AssemblyName reference in typeof(HapticPreset).Assembly.GetReferencedAssemblies())
                Assert.That(reference.Name.StartsWith("UnityEngine"), Is.False);
        }
    }
}
