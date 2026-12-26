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
    internal sealed partial class DevMenu : MonoBehaviour
    {
        private static string[] Actions => Lang.French ? ActionsFr : ActionsEn;

        private static readonly string[] ActionsFr =
        {
            "Maudire l'objet que je tiens",
            "Lever la malédiction de l'objet que je tiens",
            "Refaire le tirage des malédictions du niveau",
            "Murmurer maintenant (par moi)",
            "Auras vives on/off (visibles de loin)",
        };

        private static readonly string[] ActionsEn =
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

        private void Awake() => Instance = this;

        private void Update()
        {
            if (!ModConfig.DevMenuEnabled.Value)
            {
                _open = false;
                if (CurseAura.DebugBright && !DevCommand.HubInstalled) CurseAura.DebugBright = false;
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
                if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
                {
                    if (CurseManager.IsHost()) DevPanel.Remember("Cursed Valuables", Actions[_action] + (_action == 0 ? "  " + CurseTexts.Title(CurseTexts.All[_curse]) : ""));
                    Run();
                }
            }
            catch (Exception e)
            {
                SetStatus(Lang.T("Error: ", "Erreur : ") + e.Message);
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
            if (!CurseManager.IsHost()) { SetStatus(Lang.T("Only the host can use the dev menu.", "Seul l'hôte peut utiliser le menu dev.")); return; }
            if (_action == 4)
            {
                CurseAura.DebugBright = !CurseAura.DebugBright;
                SetStatus(CurseAura.DebugBright ? Lang.T("Bright auras on.", "Auras vives activées.") : Lang.T("Bright auras off.", "Auras vives désactivées."));
                return;
            }
            if (!cm.DevCanAct) { SetStatus(Lang.T("Wait for the level's curses to be rolled (a few seconds after loading).", "Attends le tirage des malédictions du niveau (quelques secondes après le chargement).")); return; }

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

        internal static readonly Color Accent = new Color(.78f, .57f, 1f);

        private void OnGUI()
        {
            if (!_open || !ModConfig.DevMenuEnabled.Value || Event.current.type != EventType.Repaint) return;

            var cm = CurseManager.Instance;
            bool host = CurseManager.IsHost();
            var header = new List<DevPanel.Row>();
            var rows = new List<DevPanel.Row>();
            var info = new List<string>();
            if (host)
            {
                var curse = CurseTexts.All[_curse];
                header.Add(DevPanel.Row.Choice(Lang.T("Curse", "Malédiction"), CurseTexts.Title(curse)));
                info.Add(CurseTexts.Title(curse) + Lang.T(": ", " : ") + CurseTexts.Effect(curse));
                for (int i = 0; i < Actions.Length; i++)
                    rows.Add(i == 4 ? DevPanel.Row.Toggle(Actions[i], CurseAura.DebugBright) : Actions[i]);
                if (cm != null)
                {
                    int shown = 0;
                    foreach (var l in cm.DevDebugLines())
                    {
                        if (shown++ >= 10) { info.Add("..."); break; }
                        info.Add(l);
                    }
                    if (shown == 0) info.Add(Lang.T("No cursed valuable on this level.", "Aucun objet maudit dans ce niveau."));
                }
            }

            string warning = !host ? Lang.T("Host only: curses are run by the host.", "Hôte seulement : les malédictions sont gérées par l'hôte.")
                : cm != null && !cm.DevCanAct ? Lang.T("Curses not active right now (not in a level, or still rolling).", "Malédictions inactives pour l'instant (hors niveau, ou tirage en cours).") : null;
            string key = ModConfig.DevMenuKey.Value;
            DevPanel.Draw("Cursed Valuables", Accent, header, rows, _action, warning, _statusTimer > 0f ? _status : null, info,
                Lang.T($"Up/Down: choose   Left/Right: curse   Enter: run   {key}: close", $"Haut/Bas : choisir   Gauche/Droite : malédiction   Entrée : lancer   {key} : fermer"));
        }
    }
}
