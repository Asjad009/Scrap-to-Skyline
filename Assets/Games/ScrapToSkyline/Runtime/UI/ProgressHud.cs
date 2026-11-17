using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>
    /// Code-built HUD layer for long-term progression: level badge + XP bar, next-goal line with a
    /// ground arrow, daily tasks, toasts, floating "+N" texts and a short skippable level-up celebration.
    /// Every element is pooled/created once; per-frame updates allocate nothing unless text changes.
    /// </summary>
    public sealed class ProgressHud : MonoBehaviour
    {
        private const int FloatPool = 8;
        private BenchObjective _owner;
        private RectTransform _safe;
        private TextMeshProUGUI _levelText, _xpText, _goalText, _dailyButtonText, _toastText, _celebrateTitle, _celebrateSub;
        private RectTransform _xpFill, _xpBar;
        private GameObject _dailyPanel, _toast, _celebration, _offer;
        private TextMeshProUGUI _offerTitle, _offerBody, _offerYesText;
        private System.Action _offerYes;
        private float _offerTimer;
        private readonly TextMeshProUGUI[] _dailyRows = new TextMeshProUGUI[5];
        private readonly TextMeshProUGUI[] _floats = new TextMeshProUGUI[FloatPool];
        private readonly Vector3[] _floatWorld = new Vector3[FloatPool];
        private readonly float[] _floatAge = new float[FloatPool];
        private int _nextFloat;
        private float _toastTimer, _celebrateTimer, _xpPulse;
        private Transform _arrow;
        private Material _arrowMaterial;
        private Camera _camera;
        private int _shownLevel = -1, _shownCoins = -1;
        private long _shownXp = -1;
        private string _shownGoal;
        private float _nextGoalRefresh, _forceRefreshAt;
        private long _hudVersion = long.MinValue;
        private Vector3 _goalPos;
        private bool _hasGoal;
        private Rect _lastSafe;

        internal static ProgressHud Create(BenchObjective owner)
        {
            var go = new GameObject("ProgressHud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var hud = go.AddComponent<ProgressHud>();
            hud._owner = owner;
            hud.Build();
            return hud;
        }

        public bool IsCelebrating => _celebration != null && _celebration.activeSelf;
        public string GoalText => _shownGoal;

        private void Build()
        {
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 5;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540f, 960f); scaler.matchWidthOrHeight = .5f;
            UIManager.FitPortrait(canvas);
            _safe = Rect("SafeArea", transform); Stretch(_safe);
            ApplySafeArea();

            // Level badge + XP bar to the right of the coin counter.
            var badge = Panel("LevelBadge", _safe, new Color(.10f, .55f, .52f));
            Anchor(badge, 0, 1, 0, 1, new Vector2(196, -64), new Vector2(256, -20));
            _levelText = Text("LevelText", badge, "1", 22, Color.white, TextAlignmentOptions.Center); Stretch(_levelText.rectTransform);
            _xpBar = Panel("XpBar", _safe, new Color(1f, 1f, 1f, .92f));
            Anchor(_xpBar, 0, 1, 1, 1, new Vector2(262, -56), new Vector2(-84, -28));
            _xpFill = Panel("XpFill", _xpBar, new Color(.98f, .72f, .16f));
            Anchor(_xpFill, 0, 0, 0, 1, new Vector2(2, 2), new Vector2(-2, -2));
            _xpText = Text("XpText", _xpBar, "", 13, new Color(.1f, .2f, .25f), TextAlignmentOptions.Center); Stretch(_xpText.rectTransform);

            // Next goal line under the job card.
            var goal = Panel("NextGoal", _safe, new Color(.06f, .14f, .18f, .78f));
            Anchor(goal, .5f, 1, .5f, 1, new Vector2(-254, -222), new Vector2(254, -188));
            _goalText = Text("GoalText", goal, "", 15, Color.white, TextAlignmentOptions.Center); Stretch(_goalText.rectTransform);
            _goalText.rectTransform.offsetMin = new Vector2(10, 0); _goalText.rectTransform.offsetMax = new Vector2(-10, 0);

            // Daily tasks button + collapsible panel.
            var dailyButton = Panel("DailyButton", _safe, new Color(.98f, .55f, .18f));
            Anchor(dailyButton, 1, 1, 1, 1, new Vector2(-124, -270), new Vector2(-16, -230));
            dailyButton.GetComponent<Image>().raycastTarget = true;
            var btn = dailyButton.gameObject.AddComponent<Button>(); btn.targetGraphic = dailyButton.GetComponent<Image>();
            btn.onClick.AddListener(ToggleDaily);
            _dailyButtonText = Text("DailyText", dailyButton, "DAILY", 15, Color.white, TextAlignmentOptions.Center); Stretch(_dailyButtonText.rectTransform);
            var panel = Panel("DailyPanel", _safe, new Color(1f, 1f, 1f, .96f));
            Anchor(panel, 1, 1, 1, 1, new Vector2(-300, -420), new Vector2(-16, -276));
            _dailyPanel = panel.gameObject;
            var title = Text("DailyTitle", panel, "DAILY TASKS", 15, new Color(.1f, .2f, .25f), TextAlignmentOptions.Left);
            Anchor(title.rectTransform, 0, 1, 1, 1, new Vector2(12, -26), new Vector2(-12, -4));
            for (int i = 0; i < _dailyRows.Length; i++)
            {
                _dailyRows[i] = Text("Task" + i, panel, "", 13, new Color(.15f, .25f, .3f), TextAlignmentOptions.Left);
                Anchor(_dailyRows[i].rectTransform, 0, 1, 1, 1, new Vector2(12, -52 - i * 26), new Vector2(-12, -28 - i * 26));
            }
            _dailyPanel.SetActive(false);

            // Toast.
            var toast = Panel("Toast", _safe, new Color(.08f, .55f, .35f, .95f));
            Anchor(toast, .5f, .5f, .5f, .5f, new Vector2(-200, 120), new Vector2(200, 164));
            _toastText = Text("ToastText", toast, "", 17, Color.white, TextAlignmentOptions.Center); Stretch(_toastText.rectTransform);
            _toast = toast.gameObject; _toast.SetActive(false);

            // Floating "+N" texts (pooled).
            for (int i = 0; i < FloatPool; i++)
            {
                _floats[i] = Text("Float" + i, _safe, "", 22, new Color(1f, .85f, .2f), TextAlignmentOptions.Center);
                _floats[i].rectTransform.sizeDelta = new Vector2(160, 40);
                _floats[i].fontStyle = FontStyles.Bold; _floats[i].outlineWidth = .25f; _floats[i].outlineColor = new Color32(40, 30, 0, 255);
                _floats[i].gameObject.SetActive(false);
            }

            // Full-screen celebration (level up / unlock). Tap anywhere to skip.
            var cel = Panel("Celebration", transform, new Color(.03f, .1f, .14f, .72f)); Stretch(cel);
            cel.GetComponent<Image>().raycastTarget = true;
            var skip = cel.gameObject.AddComponent<Button>(); skip.targetGraphic = cel.GetComponent<Image>();
            skip.onClick.AddListener(() => _celebrateTimer = 0f);
            _celebrateTitle = Text("Title", cel, "", 44, new Color(1f, .85f, .2f), TextAlignmentOptions.Center);
            Anchor(_celebrateTitle.rectTransform, 0, .5f, 1, .5f, new Vector2(10, 10), new Vector2(-10, 90));
            _celebrateTitle.fontStyle = FontStyles.Bold;
            _celebrateSub = Text("Sub", cel, "", 20, Color.white, TextAlignmentOptions.Center);
            Anchor(_celebrateSub.rectTransform, 0, .5f, 1, .5f, new Vector2(10, -60), new Vector2(-10, 0));
            _celebration = cel.gameObject; _celebration.SetActive(false);

            // Offer card (Starter Pack, optional rewarded bonus). Always skippable, never blocks play.
            var offer = Panel("Offer", _safe, new Color(1f, 1f, 1f, .98f));
            Anchor(offer, .5f, 0, .5f, 0, new Vector2(-240, 150), new Vector2(240, 290));
            _offerTitle = Text("OfferTitle", offer, "", 19, new Color(.1f, .2f, .25f), TextAlignmentOptions.Center);
            Anchor(_offerTitle.rectTransform, 0, 1, 1, 1, new Vector2(10, -34), new Vector2(-10, -6));
            _offerBody = Text("OfferBody", offer, "", 14, new Color(.25f, .32f, .36f), TextAlignmentOptions.Center);
            _offerBody.textWrappingMode = TextWrappingModes.Normal;
            Anchor(_offerBody.rectTransform, 0, 1, 1, 1, new Vector2(14, -82), new Vector2(-14, -36));
            var yes = Panel("OfferYes", offer, new Color(.98f, .55f, .18f)); yes.GetComponent<Image>().raycastTarget = true;
            Anchor(yes, .5f, 0, .5f, 0, new Vector2(-220, 10), new Vector2(40, 52));
            var yesBtn = yes.gameObject.AddComponent<Button>(); yesBtn.targetGraphic = yes.GetComponent<Image>();
            yesBtn.onClick.AddListener(() => { var a = _offerYes; _offerYes = null; _offer.SetActive(false); a?.Invoke(); });
            _offerYesText = Text("YesText", yes, "", 16, Color.white, TextAlignmentOptions.Center); Stretch(_offerYesText.rectTransform);
            var no = Panel("OfferNo", offer, new Color(.86f, .89f, .91f)); no.GetComponent<Image>().raycastTarget = true;
            Anchor(no, .5f, 0, .5f, 0, new Vector2(52, 10), new Vector2(220, 52));
            var noBtn = no.gameObject.AddComponent<Button>(); noBtn.targetGraphic = no.GetComponent<Image>();
            noBtn.onClick.AddListener(() => { _offerYes = null; _offer.SetActive(false); });
            var noText = Text("NoText", no, "No thanks", 15, new Color(.2f, .28f, .32f), TextAlignmentOptions.Center); Stretch(noText.rectTransform);
            _offer = offer.gameObject; _offer.SetActive(false);

            BuildArrow();
        }

        public bool IsOfferOpen => _offer != null && _offer.activeSelf;

        /// <summary>Shows a skippable offer card; it closes itself after <paramref name="seconds"/>.</summary>
        public void ShowOffer(string title, string body, string yesLabel, System.Action onYes, float seconds = 10f)
        {
            _offerTitle.text = title; _offerBody.text = body; _offerYesText.text = yesLabel;
            _offerYes = onYes; _offerTimer = seconds; _offer.SetActive(true);
        }

        private void BuildArrow()
        {
            var mesh = new Mesh { name = "GoalArrow" };
            mesh.vertices = new[] { new Vector3(0, 0, .55f), new Vector3(-.35f, 0, -.05f), new Vector3(-.12f, 0, -.05f), new Vector3(-.12f, 0, -.4f), new Vector3(.12f, 0, -.4f), new Vector3(.12f, 0, -.05f), new Vector3(.35f, 0, -.05f) };
            mesh.triangles = new[] { 0, 6, 1, 2, 5, 3, 3, 5, 4 };
            mesh.RecalculateNormals();
            var go = new GameObject("Goal arrow", typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            _arrowMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, .78f, .15f) };
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = _arrowMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            _arrow = go.transform;
            go.SetActive(false);
        }

        private void Update()
        {
            if (_owner == null) return;
            if (_lastSafe != Screen.safeArea) ApplySafeArea();
            float dt = Time.unscaledDeltaTime;
            RefreshXp(dt);
            if (Time.unscaledTime >= _nextGoalRefresh)
            {
                _nextGoalRefresh = Time.unscaledTime + .25f;
                long version = _owner.HudVersion;
                // Rebuild text only when something changed (no per-tick string garbage).
                if (version != _hudVersion || Time.unscaledTime >= _forceRefreshAt)
                {
                    _hudVersion = version; _forceRefreshAt = Time.unscaledTime + 5f;
                    RefreshGoal(); RefreshDaily();
                }
            }
            UpdateArrow();
            UpdateFloats(dt);
            if (_toast.activeSelf && (_toastTimer -= dt) <= 0f) _toast.SetActive(false);
            if (_offer.activeSelf && (_offerTimer -= dt) <= 0f) { _offerYes = null; _offer.SetActive(false); }
            if (_celebration.activeSelf)
            {
                _celebrateTimer -= dt;
                float s = 1f + .08f * Mathf.Sin(Time.unscaledTime * 10f) * Mathf.Clamp01(_celebrateTimer);
                _celebrateTitle.rectTransform.localScale = new Vector3(s, s, 1f);
                if (_celebrateTimer <= 0f) _celebration.SetActive(false);
            }
            int coins = _owner.DisplayCoins;
            if (_shownCoins >= 0 && coins > _shownCoins) FloatScreen(new Vector2(100, -96), "+" + (coins - _shownCoins));
            _shownCoins = coins;
        }

        private void RefreshXp(float dt)
        {
            int level = _owner.PlayerLevel; long xp = _owner.PlayerXp;
            if (level != _shownLevel) { _shownLevel = level; _levelText.text = level.ToString(); }
            if (xp != _shownXp || level != _shownLevel)
            {
                _shownXp = xp;
                long need = _owner.XpToNextLevel;
                _xpText.text = _owner.IsMaxPlayerLevel ? "MAX LEVEL" : xp + " / " + need + " XP";
                float f = _owner.IsMaxPlayerLevel ? 1f : need > 0 ? Mathf.Clamp01((float)xp / need) : 0f;
                _xpFill.anchorMax = new Vector2(f, 1f);
            }
            if (_xpPulse > 0f)
            {
                _xpPulse = Mathf.Max(0f, _xpPulse - dt * 4f);
                float s = 1f + .12f * _xpPulse; _xpBar.localScale = new Vector3(1f, s, 1f);
            }
        }

        private void RefreshGoal()
        {
            _hasGoal = _owner.TryGetGoal(out string text, out _goalPos);
            text = _hasGoal ? "NEXT: " + text : "";
            if (text != _shownGoal) { _shownGoal = text; _goalText.text = text; }
        }

        private void RefreshDaily()
        {
            int count = _owner.DailyTaskCount, done = 0;
            for (int i = 0; i < _dailyRows.Length; i++)
            {
                if (i >= count) { if (_dailyRows[i].text.Length > 0) _dailyRows[i].text = ""; continue; }
                bool d = _owner.DailyTaskDone(i); if (d) done++;
                string row = (d ? "<color=#1A9E5A>DONE</color>  " : "") + _owner.DailyTaskText(i) + "  " + _owner.DailyTaskProgress(i) + "/" + _owner.DailyTaskTarget(i) + "  <color=#C77A10>+" + _owner.DailyTaskReward(i) + "</color>";
                if (_dailyRows[i].text != row) _dailyRows[i].text = row;
            }
            string label = count == 0 ? "DAILY" : "DAILY " + done + "/" + count;
            if (_dailyButtonText.text != label) _dailyButtonText.text = label;
        }

        private void UpdateArrow()
        {
            var player = _owner.PlayerTransform;
            bool show = _hasGoal && player != null && Time.timeScale > 0f && !IsCelebrating && _owner.TutorialCompleted;
            if (show)
            {
                Vector3 to = _goalPos - player.position; to.y = 0f;
                show = to.sqrMagnitude > 3.2f * 3.2f;
                if (show)
                {
                    Vector3 dir = to.normalized;
                    float bob = .15f * Mathf.Sin(Time.unscaledTime * 5f);
                    _arrow.SetPositionAndRotation(player.position + dir * (1.7f + bob) + Vector3.up * .06f, Quaternion.LookRotation(dir));
                }
            }
            if (_arrow.gameObject.activeSelf != show) _arrow.gameObject.SetActive(show);
        }

        public void ShowLevelUp(int level, int coins, string accent)
        {
            string sub = "+" + coins + " coins" + (string.IsNullOrEmpty(accent) ? "" : "   New colour unlocked!");
            ShowCelebration("LEVEL " + level + "!", sub);
        }

        public void ShowCelebration(string title, string subtitle)
        {
            WorkerLife.CelebratePlayer();
            WorldFx.ConfettiAtPlayer();
            _celebrateTitle.text = title; _celebrateSub.text = subtitle;
            _celebrateTimer = 1.6f; _celebration.SetActive(true);
        }

        public void ShowToast(string text) { _toastText.text = text; _toastTimer = 2.2f; _toast.SetActive(true); }
        public void PulseXp() => _xpPulse = 1f;

        /// <summary>Floating "+N" at a world position (pooled).</summary>
        public void FloatText(Vector3 world, string text)
        {
            int i = _nextFloat; _nextFloat = (_nextFloat + 1) % FloatPool;
            _floats[i].text = text; _floatWorld[i] = world; _floatAge[i] = 0f; _floats[i].gameObject.SetActive(true);
        }

        private void FloatScreen(Vector2 anchored, string text)
        {
            int i = _nextFloat; _nextFloat = (_nextFloat + 1) % FloatPool;
            _floats[i].text = text; _floatWorld[i] = new Vector3(float.NaN, anchored.x, anchored.y); _floatAge[i] = 0f; _floats[i].gameObject.SetActive(true);
        }

        private void UpdateFloats(float dt)
        {
            if (_camera == null) _camera = Camera.main;
            for (int i = 0; i < FloatPool; i++)
            {
                if (!_floats[i].gameObject.activeSelf) continue;
                _floatAge[i] += dt;
                float t = _floatAge[i] / 1.1f;
                if (t >= 1f) { _floats[i].gameObject.SetActive(false); continue; }
                var rt = _floats[i].rectTransform;
                if (float.IsNaN(_floatWorld[i].x))
                {
                    rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
                    rt.anchoredPosition = new Vector2(_floatWorld[i].y, _floatWorld[i].z - 40f * t);
                }
                else if (_camera != null)
                {
                    Vector3 sp = _camera.WorldToScreenPoint(_floatWorld[i] + Vector3.up * t);
                    rt.anchorMin = rt.anchorMax = Vector2.zero;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(_safe, sp, null, out Vector2 local);
                    rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f);
                    rt.anchoredPosition = local;
                }
                var c = _floats[i].color; c.a = 1f - t * t; _floats[i].color = c;
            }
        }

        private void ToggleDaily() => _dailyPanel.SetActive(!_dailyPanel.activeSelf);
        public bool CloseTopPopup()
        {
            if (_celebration.activeSelf) { _celebration.SetActive(false); return true; }
            if (_offer.activeSelf) { _offerYes = null; _offer.SetActive(false); return true; }
            if (_dailyPanel.activeSelf) { _dailyPanel.SetActive(false); return true; }
            return false;
        }

        private void ApplySafeArea()
        {
            _lastSafe = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0) return;
            _safe.anchorMin = new Vector2(_lastSafe.xMin / Screen.width, _lastSafe.yMin / Screen.height);
            _safe.anchorMax = new Vector2(_lastSafe.xMax / Screen.width, _lastSafe.yMax / Screen.height);
        }

        private void OnDestroy()
        {
            if (_arrow != null) Destroy(_arrow.gameObject);
            if (_arrowMaterial != null) Destroy(_arrowMaterial);
        }

        // --- tiny uGUI helpers
        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false); return (RectTransform)go.transform;
        }
        private static RectTransform Panel(string name, Transform parent, Color color)
        {
            var rt = Rect(name, parent); var img = rt.gameObject.AddComponent<Image>(); img.color = color; img.raycastTarget = false;
            if (name != "Celebration") UiSkin.Round(img, name.Contains("Yes") || name.Contains("No") || name.Contains("Button"));
            return rt;
        }
        private static TextMeshProUGUI Text(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align)
        {
            var rt = Rect(name, parent); var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.color = color; t.alignment = align; t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis; return t;
        }
        private static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }
        private static void Anchor(RectTransform rt, float minX, float minY, float maxX, float maxY, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = new Vector2(minX, minY); rt.anchorMax = new Vector2(maxX, maxY); rt.offsetMin = offMin; rt.offsetMax = offMax;
        }
    }
}
