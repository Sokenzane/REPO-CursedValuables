using UnityEngine;

namespace CursedValuables
{
    /// <summary>A small line at the bottom of the screen while you hold a cursed valuable. IMGUI, local only.</summary>
    internal sealed class CurseHud : MonoBehaviour
    {
        private GUIStyle _style;
        private GUIStyle _shadow;
        private int _builtFor = -1;

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (!ModConfig.RevealCurseWhenHeld.Value) return;
            var cm = CurseManager.Instance;
            if (cm == null || !CurseManager.InLevel()) return;
            if (GameDirector.instance.currentState != GameDirector.gameState.Main) return;
            if (MenuManager.instance != null && MenuManager.instance.currentMenuPage != null) return;
            if (!cm.TryGetHeldCurse(out var curse)) return;

            Build();
            string cursed = Lang.T("CURSED", "MAUDIT");
            string text = $"<b><color=#B46BFF>{cursed}</color></b>  {CurseTexts.Title(curse)}: {CurseTexts.Effect(curse)}";
            string plain = $"{cursed}  {CurseTexts.Title(curse)}: {CurseTexts.Effect(curse)}";
            float s = Screen.height / 1080f;
            var r = new Rect(0f, Screen.height * 0.80f, Screen.width, 40f * s);
            GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), plain, _shadow);
            GUI.Label(r, text, _style);
        }

        private void Build()
        {
            if (_style != null && _builtFor == Screen.height) return;
            _builtFor = Screen.height;
            float s = Screen.height / 1080f;
            _style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20 * s), alignment = TextAnchor.MiddleCenter, richText = true, wordWrap = false };
            _style.normal.textColor = new Color(0.92f, 0.86f, 1f);
            _shadow = new GUIStyle(_style) { richText = false };
            _shadow.normal.textColor = new Color(0f, 0f, 0f, 0.85f);
        }
    }
}
