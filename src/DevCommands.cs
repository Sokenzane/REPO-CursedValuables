using System;
using System.Collections.Generic;
using static CursedValuables.DevCommand;

namespace CursedValuables
{
    // The same commands, for the Dev Menu's F9 window.
    internal sealed partial class DevMenu
    {
        internal IEnumerable<Dictionary<string, object>> Commands()
        {
            string Host() => CurseManager.IsHost() ? null : Lang.T("Host only.", "Hôte seulement.");
            string Blocked() => Host() ?? (CurseManager.Instance == null || !CurseManager.Instance.DevCanAct
                ? Lang.T("Curses not active right now (not in a level, or still rolling).", "Malédictions inactives pour l'instant (hors niveau, ou tirage en cours).") : null);
            Func<string> Do(int action) => () => { _action = action; _status = ""; Run(); return _status; };
            int n = CurseTexts.All.Length;

            yield return Make("curse", DevCommand.Actions, () => Actions[0], Do(0), () => CurseTexts.Title(CurseTexts.All[_curse]),
                step => _curse = (_curse + step + n) % n, null, Blocked);
            yield return Make("lift", DevCommand.Actions, () => Actions[1], Do(1), blocked: Blocked);
            yield return Make("whisper", DevCommand.Actions, () => Actions[3], Do(3), blocked: Blocked);
            yield return Make("reroll", Draws, () => Actions[2], Do(2), blocked: Blocked);
            yield return Make("auras", Display, () => Lang.T("Bright auras (see them from afar)", "Auras vives (visibles de loin)"), Do(4),
                on: () => CurseAura.DebugBright, blocked: Host);
        }

        internal IEnumerable<string> Info()
        {
            var cm = CurseManager.Instance;
            if (cm == null || !CurseManager.IsHost()) yield break;
            var curse = CurseTexts.All[_curse];
            yield return CurseTexts.Title(curse) + Lang.T(": ", " : ") + CurseTexts.Effect(curse);
            bool any = false;
            foreach (var line in cm.DevDebugLines()) { any = true; yield return line; }
            if (!any) yield return Lang.T("No cursed valuable on this level.", "Aucun objet maudit dans ce niveau.");
        }
    }
}
