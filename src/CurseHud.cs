using UnityEngine;

namespace CursedValuables
{
    /// <summary>Two short lines low on the screen while you hold a cursed valuable. Local only.</summary>
    internal sealed class CurseHud : MonoBehaviour
    {
        private static readonly Color Purple = new Color32(199, 146, 255, 255);

        private readonly Hud _hud = new Hud();
        private string _shown;
        private float _shownAt;

        private void LateUpdate()
        {
            if (!TryGetCurse(out var curse))
            {
                _shown = null;
                _hud.Hide();
                return;
            }

            string title = Lang.T("Cursed: ", "Maudit : ") + CurseTexts.Title(curse);
            if (_shown == null) _shownAt = Time.unscaledTime;
            _shown = title;
            _hud.Begin(transform);
            _hud.Text(title, 0f, -300f, Hud.Main, Purple, Hud.Side.Center, 1f + 0.18f * Hud.Pop(_shownAt));
            string effect = CurseTexts.Effect(curse);
            if (effect.Length > 0) effect = char.ToUpperInvariant(effect[0]) + effect.Substring(1);
            _hud.Text(effect, 0f, -328f, Hud.Small, Hud.Ink);
            _hud.End();
        }

        private static bool TryGetCurse(out CurseType curse)
        {
            curse = default;
            if (!ModConfig.RevealCurseWhenHeld.Value) return false;
            var cm = CurseManager.Instance;
            if (cm == null || !CurseManager.InLevel()) return false;
            if (GameDirector.instance == null || GameDirector.instance.currentState != GameDirector.gameState.Main) return false;
            return !Hud.MenuOpen && cm.TryGetHeldCurse(out curse);
        }
    }
}
