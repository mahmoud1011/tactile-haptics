using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TactileFoundry.Haptics.Samples
{
    [RequireComponent(typeof(TargetGame))]
    public sealed class HapticsPlayground : MonoBehaviour
    {
        [SerializeField] private AudioClip hitSound;
        [SerializeField] private AudioClip missSound;
        private TMP_FontAsset font;
        private bool ownsFont;
        private Canvas canvas;
        private RectTransform safeArea;
        private TargetGame game;
        private TextMeshProUGUI diagnostics;
        private TextMeshProUGUI score;
        private TextMeshProUGUI feedback;
        private UnityEngine.UI.Button enabledButton;
        private UnityEngine.UI.Button target;
        private AudioSource audioSource;
        private DispatchBenchmark benchmark;
        private TextMeshProUGUI benchmarkStatus;
        private readonly Color ink = new Color(0.90f, 0.94f, 0.98f);
        private readonly Color surface = new Color(0.10f, 0.15f, 0.21f);
        private readonly Color accent = new Color(0.30f, 0.91f, 0.73f);
        private float refreshAt;

        private void Start()
        {
            game = GetComponent<TargetGame>();
            if (TMP_Settings.instance == null)
                throw new InvalidOperationException("Import TMP Essentials before running Haptics Playground.");
            font = TMP_Settings.defaultFontAsset;
            if (font == null)
            {
                font = TMP_FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
                ownsFont = true;
            }
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            if (FindFirstObjectByType<AudioListener>() == null) gameObject.AddComponent<AudioListener>();
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                // No compile-time dependency on the optional Input System package.
                var module = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
                if (module == null) throw new InvalidOperationException("Install/configure an EventSystem input module.");
                events.AddComponent(module);
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
            canvas = new GameObject("TactilePlayground", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.matchWidthOrHeight = 0.5f;
            var background = Rect("Background", canvas.transform);
            Stretch(background);
            background.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.035f, 0.065f, 0.10f);
            safeArea = Rect("SafeArea", canvas.transform);
            Stretch(safeArea);
            var scroll = safeArea.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            var viewport = Rect("Viewport", safeArea);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<UnityEngine.UI.Image>().color = Color.clear;
            var content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 20, 24);
            layout.spacing = 12; layout.childControlWidth = true; layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport; scroll.content = content;

            Label(content, "TACTILE FOUNDRY", 22, 34, accent);
            Label(content, "Feel the interaction.", 42, 64, ink);
            Label(content, "Native presets · visible feedback · honest diagnostics", 20, 36, ink);
            diagnostics = Label(content, "", 20, 110, ink);
            enabledButton = Button(content, "", () => Haptics.Enabled = !Haptics.Enabled, 52);
            Button(content, "Rate limit: toggle 40 ms / off", () => Haptics.MinimumInterval = Haptics.MinimumInterval > 0 ? 0 : 0.04, 52);
            var grid = Rect("Presets", content);
            Size(grid, 224);
            var gridLayout = grid.gameObject.AddComponent<GridLayoutGroup>();
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 2; gridLayout.cellSize = new Vector2(300, 48);
            gridLayout.spacing = new Vector2(10, 8);
            foreach (HapticPreset preset in Enum.GetValues(typeof(HapticPreset)))
            {
                var captured = preset;
                Button(grid, preset.ToString(), () => Haptics.Play(captured), 48);
            }
            grid.gameObject.AddComponent<ResponsivePresetGrid>();
            score = Label(content, "", 26, 44, accent);
            var arena = Rect("TargetArena", content);
            Size(arena, 260);
            arena.gameObject.AddComponent<UnityEngine.UI.Image>().color = surface;
            arena.gameObject.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(game.Miss);
            target = Button(arena, "TAP", game.Hit, 72);
            var targetRect = (RectTransform)target.transform;
            targetRect.anchorMin = targetRect.anchorMax = new Vector2(0.5f, 0.5f);
            targetRect.sizeDelta = new Vector2(112, 72);
            target.GetComponent<UnityEngine.UI.Image>().color = new Color(0.10f, 0.43f, 0.36f);
            var targetColors = target.colors;
            targetColors.highlightedColor = new Color(0.80f, 1, 0.92f);
            targetColors.pressedColor = new Color(0.55f, 0.85f, 0.74f);
            target.colors = targetColors;
            feedback = Label(content, "Tap 10 targets. Misses warn; completion celebrates.", 20, 56, ink);
            Button(content, "Restart target game", game.Restart, 52);
            Button(content, "Rapid-fire test: 10 calls", RapidFire, 52);
            benchmark = gameObject.AddComponent<DispatchBenchmark>();
            Button(content, "Measure dispatch time (~11 seconds)", benchmark.Begin, 52);
            benchmarkStatus = Label(content, benchmark.Status, 18, 80, ink);
            Label(content, "Dispatched means the OS accepted a request. It does not prove motor response. iOS is experimental.", 18, 72, ink);
            game.Changed += RefreshGame;
            game.Feedback += OnFeedback;
            RefreshGame();
        }

        private void Update()
        {
            if (safeArea == null) return;
            Rect safe = Screen.safeArea;
            safeArea.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            if (Time.unscaledTime < refreshAt) return;
            refreshAt = Time.unscaledTime + 0.1f;
            var c = Haptics.Capabilities; var d = Haptics.Diagnostics;
            benchmarkStatus.text = benchmark.Status;
            diagnostics.text = $"{c.Backend} | availability: {c.Availability}\nCancel: {c.CanCancel} | simulated: {c.IsSimulation} | interval: {Haptics.MinimumInterval * 1000:F0} ms\n" +
                (d.HasCommand ? $"#{d.CommandCount} {d.LastPreset} → {d.LastResult}" : "No commands yet");
            enabledButton.GetComponentInChildren<TextMeshProUGUI>().text = Haptics.Enabled ? "Haptics enabled — tap to disable" : "Haptics disabled — tap to enable";
        }

        private void RefreshGame()
        {
            score.text = game.Complete ? "Complete! Restart to play again." : $"TARGETS  {game.Score} / {game.Goal}";
            target.gameObject.SetActive(!game.Complete);
            ((RectTransform)target.transform).anchoredPosition = new Vector2(
                Mathf.Sin(game.Score * 2.4f) * 180, Mathf.Cos(game.Score * 1.7f) * 70);
        }
        private void OnFeedback(bool hit)
        {
            feedback.text = hit ? (game.Complete ? "Success — all targets cleared." : "Hit! Find the next target.") : "Miss — tap the green target.";
            feedback.color = hit ? accent : new Color(1, 0.70f, 0.45f);
            var clip = hit ? hitSound : missSound;
            if (clip != null) audioSource.PlayOneShot(clip);
        }
        private void RapidFire()
        {
            int accepted = 0;
            for (int i = 0; i < 10; i++)
            {
                var result = Haptics.Play(HapticPreset.Selection);
                if (result == HapticResult.Dispatched || result == HapticResult.Simulated) accepted++;
            }
            feedback.text = $"Rapid fire: {accepted}/10 dispatched or simulated.";
        }
        private void OnDestroy()
        {
            if (game != null) { game.Changed -= RefreshGame; game.Feedback -= OnFeedback; }
            if (ownsFont && font != null) Destroy(font);
        }
        private static RectTransform Rect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); return rect;
        }
        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
        private static void Size(RectTransform rect, float height)
        {
            var element = rect.gameObject.AddComponent<LayoutElement>();
            element.minHeight = element.preferredHeight = height;
        }
        private TextMeshProUGUI Label(Transform parent, string text, float fontSize, float height, Color color)
        {
            var rect = Rect("Label", parent); Size(rect, height);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font; label.text = text; label.fontSize = fontSize; label.color = color;
            label.raycastTarget = false; return label;
        }
        private UnityEngine.UI.Button Button(Transform parent, string text, Action click, float height)
        {
            var rect = Rect(text.Length > 0 ? text : "Enabled", parent); Size(rect, height);
            rect.gameObject.AddComponent<UnityEngine.UI.Image>().color = surface;
            var button = rect.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.onClick.AddListener(() => click());
            var label = Label(rect, text, 22, height, ink);
            Stretch((RectTransform)label.transform);
            label.alignment = TextAlignmentOptions.Center;
            return button;
        }
    }
}
