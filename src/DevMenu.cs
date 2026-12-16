using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CursedValuables
{
    /// <summary>
    /// Keyboard-driven test menu (arrows + Enter), so it never fights the game for the mouse.
    /// Disabled unless DevMenuEnabled is set; actions only run on the host.
    /// </summary>
    internal sealed class DevMenu : MonoBehaviour
    {
        private static readonly string[] Actions =
        {
            "Curse the valuable I hold",
            "Lift the curse of the valuable I hold",
            "Roll this level's curses again",
            "Whisper now (through me)",
            "Toggle bright auras (see them from afar)",
        };

        /// <summary>The running menu, used by the optional Dev Hub (see DevHubEntry).</summary>
        internal static DevMenu Instance { get; private set; }

        /// <summary>Opened or closed by the menu's own key, or by the Dev Hub.</summary>
        internal bool IsOpen { get => _open; set => _open = value; }

        private bool _open;
        private int _curse;
        private int _action;
        private string _status = "";
        private float _statusTimer;

        private Key _key = Key.F10;
        private string _keyRaw;

        private GUIStyle _text;
        private GUIStyle _title;
        private Texture2D _bg;
        private int _builtFor = -1;

        private void Awake() => Instance = this;

        private void Update()
        {
            if (!ModConfig.DevMenuEnabled.Value)
            {
                _open = false;
                if (CurseAura.DebugBright) CurseAura.DebugBright = false;
                return;
            }

            var kb = Keyboard.current;
            if (kb == null) return;

            if (_keyRaw != ModConfig.DevMenuKey.Value)
            {
                _keyRaw = ModConfig.DevMenuKey.Value;
                _key = KeyChoices.Parse(_keyRaw, Key.F10);
            }

            try
            {
                if (!SafeNoTextInput()) return;
                if (kb[_key].wasPressedThisFrame) _open = !_open;
                if (!_open) return;

                int n = CurseTexts.All.Length;
                if (kb.upArrowKey.wasPressedThisFrame) _action = (_action + Actions.Length - 1) % Actions.Length;
                if (kb.downArrowKey.wasPressedThisFrame) _action = (_action + 1) % Actions.Length;
                if (kb.leftArrowKey.wasPressedThisFrame) _curse = (_curse + n - 1) % n;
                if (kb.rightArrowKey.wasPressedThisFrame) _curse = (_curse + 1) % n;
                if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Run();
            }
            catch (Exception e)
            {
                SetStatus("Error: " + e.Message);
                Plugin.Log.LogError($"Dev menu: {e}");
            }

            if (_statusTimer > 0f) _statusTimer -= Time.unscaledDeltaTime;
        }

        private static bool SafeNoTextInput()
        {
            try { return SemiFunc.NoTextInputsActive(); }
            catch { return true; }
        }

        private void Run()
        {
            var cm = CurseManager.Instance;
            if (cm == null) return;
            if (!CurseManager.IsHost()) { SetStatus("Only the host can use the dev menu."); return; }
            if (_action == 4)
            {
                CurseAura.DebugBright = !CurseAura.DebugBright;
                SetStatus(CurseAura.DebugBright ? "Bright auras on." : "Bright auras off.");
                return;
            }
            if (!cm.DevCanAct) { SetStatus("Wait for the level's curses to be rolled (a few seconds after loading)."); return; }

            switch (_action)
            {
                case 0: SetStatus(cm.DevCurseHeld(CurseTexts.All[_curse])); break;
                case 1: SetStatus(cm.DevUncurseHeld()); break;
                case 2: SetStatus(cm.DevReroll()); break;
                case 3: SetStatus(cm.DevWhisperNow()); break;
            }
        }

        private void SetStatus(string msg)
        {
            _status = msg;
            _statusTimer = 6f;
        }

        private void OnGUI()
        {
            if (!_open || !ModConfig.DevMenuEnabled.Value) return;
            if (Event.current.type != EventType.Repaint) return;
            BuildStyles();

            var cm = CurseManager.Instance;
            var lines = new List<(string text, GUIStyle style)>();
            lines.Add(("CURSED VALUABLES  -  DEV MENU", _title));

            if (!CurseManager.IsHost())
            {
                lines.Add(("<color=#FF9C8A>Host only: curses are run by the host.</color>", _text));
            }
            else
            {
                var curse = CurseTexts.All[_curse];
                lines.Add(($"Curse:  <b>[ {CurseTexts.Title(curse)} ]</b>  (Left/Right)   <color=#C9C9C9>{CurseTexts.Effect(curse)}</color>", _text));
                lines.Add(("", _text));
                for (int i = 0; i < Actions.Length; i++)
                {
                    bool sel = i == _action;
                    string label = Actions[i];
                    if (i == 4) label += CurseAura.DebugBright ? "  [ON]" : "  [off]";
                    lines.Add((sel ? $"<color=#C792FF>> {label}</color>" : $"   {label}", _text));
                }
                lines.Add(("", _text));
                if (cm != null && !cm.DevCanAct)
                    lines.Add(("<color=#FF9C8A>Curses not active right now (not in a level, or still rolling).</color>", _text));
                if (_statusTimer > 0f && !string.IsNullOrEmpty(_status))
                    lines.Add(($"<color=#7CFF8A>{_status}</color>", _text));
                if (cm != null)
                {
                    int shown = 0;
                    foreach (var l in cm.DevDebugLines())
                    {
                        if (shown++ >= 10) { lines.Add(("<color=#BFD8FF>...</color>", _text)); break; }
                        lines.Add(($"<color=#BFD8FF>{l}</color>", _text));
                    }
                    if (shown == 0) lines.Add(("<color=#9A9A9A>No cursed valuable on this level.</color>", _text));
                }
            }
            lines.Add(("", _text));
            lines.Add(($"<color=#9A9A9A>Up/Down: action   Left/Right: curse   Enter: run   {ModConfig.DevMenuKey.Value}: close</color>", _text));

            float s = Screen.height / 1080f;
            float lineH = _text.fontSize * 1.4f;
            float width = 640f * s;
            float height = 20f * s + lines.Count * lineH + 8f * s;
            var rect = new Rect(20f * s, Screen.height * 0.18f, width, height);
            GUI.DrawTexture(rect, _bg);

            float y = rect.y + 10f * s;
            foreach (var (text, style) in lines)
            {
                GUI.Label(new Rect(rect.x + 12f * s, y, width - 24f * s, lineH * 1.2f), text, style);
                y += lineH;
            }
        }

        private void BuildStyles()
        {
            if (_text != null && _builtFor == Screen.height) return;
            _builtFor = Screen.height;
            float s = Screen.height / 1080f;
            _text = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15 * s), richText = true, wordWrap = false, clipping = TextClipping.Clip };
            _text.normal.textColor = Color.white;
            _title = new GUIStyle(_text) { fontSize = Mathf.RoundToInt(18 * s), fontStyle = FontStyle.Bold };
            _title.normal.textColor = new Color(0.78f, 0.57f, 1f);
            if (_bg == null)
            {
                _bg = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
                _bg.SetPixel(0, 0, new Color(0.05f, 0.03f, 0.08f, 0.85f));
                _bg.Apply();
            }
        }
    }
}
