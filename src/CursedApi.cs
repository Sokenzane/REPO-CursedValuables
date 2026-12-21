using UnityEngine;

namespace CursedValuables
{
    /// <summary>
    /// Small API for other mods (Taxman Contracts and Safe Cracking use it through reflection, so no
    /// mod needs another). Answers are only meaningful on the host, where the curses are rolled.
    /// Keep the member names and signatures stable.
    /// </summary>
    public static class CursedApi
    {
        /// <summary>Bumped if a member changes meaning.</summary>
        public const int Version = 1;

        /// <summary>True when the mod is turned on in its config.</summary>
        public static bool IsEnabled() => ModConfig.Enabled.Value;

        /// <summary>
        /// Number of cursed valuables still on the map this level, or -1 while the level's curses
        /// have not been rolled yet (or when this machine is not the host).
        /// </summary>
        public static int CursedCount()
        {
            var cm = CurseManager.Instance;
            return cm != null ? cm.ApiCursedCount() : -1;
        }

        /// <summary>True if this valuable (its GameObject or any of its components) is cursed right now.</summary>
        public static bool IsCursed(GameObject valuable)
        {
            var cm = CurseManager.Instance;
            if (cm == null || valuable == null) return false;
            var v = valuable.GetComponent<ValuableObject>();
            return v != null && cm.ApiIsCursed(v);
        }
    
        /// <summary>
        /// Host only, during a level: curses this valuable with a random curse that fits it (same value
        /// rules as a normal curse). Returns true if it is cursed afterwards. Added in 1.2.0.
        /// </summary>
        public static bool Curse(GameObject valuable)
        {
            var cm = CurseManager.Instance;
            if (cm == null || valuable == null) return false;
            var v = valuable.GetComponent<ValuableObject>();
            return v != null && cm.ApiCurse(v);
        }
    }
}
