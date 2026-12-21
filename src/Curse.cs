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
            CurseType.Beacon => Lang.T("Beacon", "Balise"),
            CurseType.Anchor => Lang.T("Anchor", "Ancre"),
            CurseType.Whisper => Lang.T("Whisper", "Murmure"),
            CurseType.Fragile => Lang.T("Fragile", "Fragile"),
            _ => t.ToString(),
        };

        public static string Effect(CurseType t) => t switch
        {
            CurseType.Beacon => Lang.T("it calls nearby monsters while carried", "il attire les monstres proches quand on le porte"),
            CurseType.Anchor => Lang.T("it grows heavier the longer you carry it", "il s'alourdit à mesure qu'on le porte"),
            CurseType.Whisper => Lang.T("it whispers through its carrier, and monsters listen", "il murmure par la bouche de son porteur, et les monstres écoutent"),
            CurseType.Fragile => Lang.T("it loses value every second you hold it", "il perd de la valeur à chaque seconde où tu le tiens"),
            _ => "",
        };

        public static string[] WhisperLines => Lang.French ? WhisperLinesFr : WhisperLinesEn;

        private static readonly string[] WhisperLinesFr =
        {
            "pose-moi",
            "ils t'entendent",
            "plus près",
            "il est juste derrière toi",
            "ne me lâche pas",
            "le taxman arrive",
            "je sais où tu te caches",
            "nous ne sommes pas seuls",
            "garde-moi",
            "retourne-toi",
            "tu n'y arriveras pas",
            "ils ont faim",
        };

        private static readonly string[] WhisperLinesEn =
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
