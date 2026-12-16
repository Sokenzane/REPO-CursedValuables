namespace CursedValuables
{
    internal enum CurseType
    {
        Beacon = 0,
        Anchor = 1,
        Whisper = 2,
        Fragile = 3,
    }

    internal static class CurseTexts
    {
        public static readonly CurseType[] All = { CurseType.Beacon, CurseType.Anchor, CurseType.Whisper, CurseType.Fragile };

        public static string Title(CurseType t) => t switch
        {
            CurseType.Beacon => "Beacon",
            CurseType.Anchor => "Anchor",
            CurseType.Whisper => "Whisper",
            CurseType.Fragile => "Fragile",
            _ => t.ToString(),
        };

        public static string Effect(CurseType t) => t switch
        {
            CurseType.Beacon => "it calls nearby monsters while carried",
            CurseType.Anchor => "it grows heavier the longer you carry it",
            CurseType.Whisper => "it whispers through its carrier, and monsters listen",
            CurseType.Fragile => "it loses value every second you hold it",
            _ => "",
        };

        public static readonly string[] WhisperLines =
        {
            "put me down",
            "they can hear you",
            "closer",
            "it is right behind you",
            "do not let go",
            "the taxman is coming",
            "I know where you hide",
            "we are not alone",
            "keep me",
            "turn around",
            "you will not make it",
            "they are hungry",
        };
    }
}
