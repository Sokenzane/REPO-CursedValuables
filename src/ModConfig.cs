using BepInEx.Configuration;

namespace CursedValuables
{
    /// <summary>All user settings. Curse rules are read on the host only; visuals and keys are local.</summary>
    internal static class ModConfig
    {
        // General (host)
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<int> CursedChancePercent;
        public static ConfigEntry<int> MinPerLevel;
        public static ConfigEntry<int> MaxPerLevel;
        public static ConfigEntry<float> ValueMultiplierMin;
        public static ConfigEntry<float> ValueMultiplierMax;

        // Curses (host)
        public static ConfigEntry<bool> BeaconEnabled;
        public static ConfigEntry<float> BeaconRadius;
        public static ConfigEntry<float> BeaconInterval;

        public static ConfigEntry<bool> AnchorEnabled;
        public static ConfigEntry<float> AnchorGrowthPerSecond;
        public static ConfigEntry<float> AnchorMaxMultiplier;

        public static ConfigEntry<bool> WhisperEnabled;
        public static ConfigEntry<float> WhisperIntervalMin;
        public static ConfigEntry<float> WhisperIntervalMax;
        public static ConfigEntry<float> WhisperNoiseRadius;

        public static ConfigEntry<bool> FragileEnabled;
        public static ConfigEntry<float> FragileLossPercentPerSecond;
        public static ConfigEntry<int> FragileFloorPercent;

        // Visuals (local)
        public static ConfigEntry<bool> AuraEnabled;
        public static ConfigEntry<float> AuraVisibleDistance;
        public static ConfigEntry<float> AuraIntensity;
        public static ConfigEntry<bool> RevealCurseWhenHeld;

        // Developer (local)
        public static ConfigEntry<bool> DevMenuEnabled;
        public static ConfigEntry<string> DevMenuKey;

        public static void Bind(ConfigFile cfg)
        {
            const string g = "1. General";
            Enabled = cfg.Bind(g, "Enabled", true, "Turn cursed valuables on or off (host setting).");
            CursedChancePercent = cfg.Bind(g, "CursedChancePercent", 5,
                new ConfigDescription("Chance for each valuable on the map to be cursed (host setting).", new AcceptableValueRange<int>(0, 100)));
            MinPerLevel = cfg.Bind(g, "MinPerLevel", 1,
                new ConfigDescription("At least this many valuables are cursed on every level, if the map has enough (host setting).", new AcceptableValueRange<int>(0, 20)));
            MaxPerLevel = cfg.Bind(g, "MaxPerLevel", 5,
                new ConfigDescription("Never more than this many cursed valuables per level (host setting).", new AcceptableValueRange<int>(0, 50)));
            ValueMultiplierMin = cfg.Bind(g, "ValueMultiplierMin", 2f,
                new ConfigDescription("A cursed valuable is worth at least this many times its normal price (host setting).", new AcceptableValueRange<float>(1f, 10f)));
            ValueMultiplierMax = cfg.Bind(g, "ValueMultiplierMax", 3f,
                new ConfigDescription("A cursed valuable is worth at most this many times its normal price (host setting).", new AcceptableValueRange<float>(1f, 10f)));

            const string c1 = "2. Beacon";
            BeaconEnabled = cfg.Bind(c1, "Enabled", true, "Beacon: while carried, the valuable calls nearby monsters to its position.");
            BeaconRadius = cfg.Bind(c1, "Radius", 15f,
                new ConfigDescription("Monsters within this many meters come to investigate.", new AcceptableValueRange<float>(3f, 60f)));
            BeaconInterval = cfg.Bind(c1, "IntervalSeconds", 5f,
                new ConfigDescription("Seconds between two calls while the valuable is carried.", new AcceptableValueRange<float>(1f, 60f)));

            const string c2 = "3. Anchor";
            AnchorEnabled = cfg.Bind(c2, "Enabled", true, "Anchor: the valuable grows heavier the longer it is carried.");
            AnchorGrowthPerSecond = cfg.Bind(c2, "GrowthPerSecond", 0.25f,
                new ConfigDescription("Extra weight per second of carrying, as a multiple of its normal weight (0.25 = +25% per second).", new AcceptableValueRange<float>(0.01f, 2f)));
            AnchorMaxMultiplier = cfg.Bind(c2, "MaxMultiplier", 4f,
                new ConfigDescription("The weight never goes above this multiple of its normal weight. It slowly returns to normal once dropped.", new AcceptableValueRange<float>(1f, 20f)));

            const string c3 = "4. Whisper";
            WhisperEnabled = cfg.Bind(c3, "Enabled", true, "Whisper: the carrier's voice whispers creepy lines (text-to-speech, heard by everyone nearby).");
            WhisperIntervalMin = cfg.Bind(c3, "IntervalMinSeconds", 10f,
                new ConfigDescription("Shortest wait between two whispers while carried.", new AcceptableValueRange<float>(3f, 120f)));
            WhisperIntervalMax = cfg.Bind(c3, "IntervalMaxSeconds", 20f,
                new ConfigDescription("Longest wait between two whispers while carried.", new AcceptableValueRange<float>(3f, 120f)));
            WhisperNoiseRadius = cfg.Bind(c3, "NoiseRadius", 8f,
                new ConfigDescription("Monsters within this many meters hear each whisper and come to investigate. 0 turns this off.", new AcceptableValueRange<float>(0f, 40f)));

            const string c4 = "5. Fragile";
            FragileEnabled = cfg.Bind(c4, "Enabled", true, "Fragile: the valuable loses value every second it is held.");
            FragileLossPercentPerSecond = cfg.Bind(c4, "LossPercentPerSecond", 3f,
                new ConfigDescription("Value lost per second of holding, as a percentage of its full (cursed) value.", new AcceptableValueRange<float>(0.5f, 20f)));
            FragileFloorPercent = cfg.Bind(c4, "FloorPercent", 25,
                new ConfigDescription("The curse alone never takes the value below this percentage, so it never destroys the valuable by itself (falls and hits still can).", new AcceptableValueRange<int>(16, 100)));

            const string v = "6. Visuals";
            AuraEnabled = cfg.Bind(v, "AuraEnabled", true, "Show a faint purple aura around cursed valuables (local setting; needs the mod on your side).");
            AuraVisibleDistance = cfg.Bind(v, "AuraVisibleDistance", 6f,
                new ConfigDescription("The aura only shows when you are this close, so you have to look closely.", new AcceptableValueRange<float>(1f, 50f)));
            AuraIntensity = cfg.Bind(v, "AuraIntensity", 1.2f,
                new ConfigDescription("Brightness of the aura.", new AcceptableValueRange<float>(0.1f, 5f)));
            RevealCurseWhenHeld = cfg.Bind(v, "RevealCurseWhenHeld", true, "Show which curse a valuable carries while you hold it (local setting).");

            const string d = "7. Developer";
            DevMenuEnabled = cfg.Bind(d, "DevMenuEnabled", false,
                "Enable the dev / test menu (host only). It can curse and uncurse valuables, so leave it off in normal games.");
            DevMenuKey = cfg.Bind(d, "DevMenuKey", "F10",
                KeyChoices.Describe("Key that opens or closes the dev menu. F9 is kept free for the Sokenzane Dev Hub."));
        }
    }
}
