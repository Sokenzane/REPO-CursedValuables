using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CursedValuables
{
    [BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
    public class Plugin : BaseUnityPlugin
    {
        internal static Plugin Instance { get; private set; }
        internal static ManualLogSource Log { get; private set; }

        private Harmony _harmony;

        private void Awake()
        {
            Instance = this;
            Log = Logger;
            Lang.Bind(Config, "1. General");
            ModConfig.Bind(Config);
            Lang.LocalizeConfig(Config);

            // The mod currently needs no patch: it only reads game state and calls the game's own
            // networked methods. The Harmony instance is kept so future hooks share one owner id.
            _harmony = new Harmony(PluginInfo.Guid);

            // BepInEx's own manager object can be destroyed by some games on scene load,
            // so the runtime lives on its own persistent, hidden GameObject.
            var host = new GameObject("CursedValuables.Runtime");
            host.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(host);
            host.AddComponent<CurseManager>();
            host.AddComponent<CurseHud>();
            host.AddComponent<DevMenu>();

            Log.LogInfo($"{PluginInfo.Name} {PluginInfo.Version} loaded.");
        }
    }

    internal static class PluginInfo
    {
        public const string Guid = "Sokenzane.CursedValuables";
        public const string Name = "Cursed Valuables";
        public const string Version = "1.2.3";
    }
}
