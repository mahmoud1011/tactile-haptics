using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace TactileFoundry.Haptics.Editor
{
    public sealed class HapticsWindow : EditorWindow
    {
        private Label diagnostics;
        private VisualElement controls;
        private Toggle enabledToggle;
        private DoubleField interval;

        [MenuItem("Window/Tactile Foundry/Haptics")]
        public static void Open() => GetWindow<HapticsWindow>("Tactile Haptics");

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            rootVisualElement.style.paddingLeft = rootVisualElement.style.paddingRight = 16;
            rootVisualElement.Add(new HelpBox("EDITOR SIMULATION — no physical haptics. Enter Play Mode to test routing.", HelpBoxMessageType.Info));
            controls = new VisualElement();
            enabledToggle = new Toggle("Enabled");
            enabledToggle.RegisterValueChangedCallback(e => { if (EditorApplication.isPlaying) Haptics.Enabled = e.newValue; });
            controls.Add(enabledToggle);
            interval = new DoubleField("Minimum interval (seconds)");
            interval.RegisterValueChangedCallback(e =>
            {
                if (!EditorApplication.isPlaying) return;
                if (double.IsNaN(e.newValue) || double.IsInfinity(e.newValue) || e.newValue < 0)
                    interval.SetValueWithoutNotify(Haptics.MinimumInterval);
                else Haptics.MinimumInterval = e.newValue;
            });
            controls.Add(interval);
            foreach (HapticPreset preset in Enum.GetValues(typeof(HapticPreset)))
            {
                var captured = preset;
                controls.Add(new Button(() => Haptics.Play(captured)) { text = preset.ToString() });
            }
            rootVisualElement.Add(controls);
            diagnostics = new Label();
            diagnostics.style.whiteSpace = WhiteSpace.Normal;
            rootVisualElement.Add(diagnostics);
            rootVisualElement.schedule.Execute(Refresh).Every(100);
        }

        private void Refresh()
        {
            controls.SetEnabled(EditorApplication.isPlaying && !EditorApplication.isCompiling);
            if (!EditorApplication.isPlaying || EditorApplication.isCompiling) { diagnostics.text = "Waiting for Play Mode."; return; }
            enabledToggle.SetValueWithoutNotify(Haptics.Enabled);
            interval.SetValueWithoutNotify(Haptics.MinimumInterval);
            var d = Haptics.Diagnostics;
            diagnostics.text = d.HasCommand ? $"{Haptics.Capabilities.Backend}\n#{d.CommandCount}: {d.LastPreset} → {d.LastResult}\n{d.TimestampSeconds:F3}s\n{d.LastError}" : "No commands yet.";
        }
    }
}
