using System.Collections.Generic;

namespace CursedValuables
{
    // French names and descriptions of this mod's config options (see LangConfig.cs).
    internal static partial class Lang
    {
        static readonly Dictionary<string, string> ConfigNamesFr = new Dictionary<string, string>
        {
            ["Language"] = "Langue",
            ["1. General"] = "1. Général",
            ["General"] = "Général",
            ["Enabled"] = "Activé",
            ["RewardK"] = "Récompense (K)",
            ["DevMenuEnabled"] = "Menu de test activé",
            ["DevMenuKey"] = "Touche du menu de test",
            ["Volume"] = "Volume",
            ["2. Beacon"] = "2. Balise",
            ["3. Anchor"] = "3. Ancre",
            ["4. Whisper"] = "4. Murmure",
            ["5. Fragile"] = "5. Fragile",
            ["6. Visuals"] = "6. Visuels",
            ["7. Developer"] = "7. Développeur",
            ["CursedChancePercent"] = "Chance d'être maudit (%)",
            ["MinPerLevel"] = "Minimum par niveau",
            ["MaxPerLevel"] = "Maximum par niveau",
            ["ValueMultiplierMin"] = "Multiplicateur de valeur min",
            ["ValueMultiplierMax"] = "Multiplicateur de valeur max",
            ["Radius"] = "Rayon",
            ["IntervalSeconds"] = "Intervalle (s)",
            ["GrowthPerSecond"] = "Hausse par seconde",
            ["MaxMultiplier"] = "Multiplicateur max",
            ["IntervalMinSeconds"] = "Intervalle min (s)",
            ["IntervalMaxSeconds"] = "Intervalle max (s)",
            ["NoiseRadius"] = "Rayon du bruit",
            ["LossPercentPerSecond"] = "Perte par seconde (%)",
            ["FloorPercent"] = "Plancher (%)",
            ["AuraEnabled"] = "Aura activée",
            ["AuraVisibleDistance"] = "Distance de l'aura",
            ["AuraIntensity"] = "Intensité de l'aura",
            ["RevealCurseWhenHeld"] = "Révéler la malédiction en main",
        };

        static readonly Dictionary<string, string> ConfigDescFr = new Dictionary<string, string>
        {
            ["1. General|Enabled"] = "Active ou coupe les objets maudits (réglage de l'hôte).",
            ["1. General|CursedChancePercent"] = "Chance pour chaque objet de valeur de la carte d'être maudit (réglage de l'hôte).",
            ["1. General|MinPerLevel"] = "Au moins ce nombre d'objets maudits par niveau, si la carte en a assez (réglage de l'hôte).",
            ["1. General|MaxPerLevel"] = "Jamais plus que ce nombre d'objets maudits par niveau (réglage de l'hôte).",
            ["1. General|ValueMultiplierMin"] = "Un objet maudit vaut au moins ce nombre de fois son prix normal (réglage de l'hôte).",
            ["1. General|ValueMultiplierMax"] = "Un objet maudit vaut au plus ce nombre de fois son prix normal (réglage de l'hôte).",
            ["2. Beacon|Enabled"] = "Balise : quand on le porte, l'objet appelle les monstres proches vers lui.",
            ["2. Beacon|Radius"] = "Les monstres à moins de ce nombre de mètres viennent voir.",
            ["2. Beacon|IntervalSeconds"] = "Secondes entre deux appels pendant qu'on porte l'objet.",
            ["3. Anchor|Enabled"] = "Ancre : l'objet devient plus lourd plus on le porte longtemps.",
            ["3. Anchor|GrowthPerSecond"] = "Poids ajouté par seconde de portage, en multiple de son poids normal (0.25 = +25 % par seconde).",
            ["3. Anchor|MaxMultiplier"] = "Le poids ne dépasse jamais ce multiple de son poids normal. Il redescend doucement une fois posé.",
            ["4. Whisper|Enabled"] = "Murmure : la voix du porteur murmure des phrases glauques (synthèse vocale, entendue par tous ceux qui sont proches).",
            ["4. Whisper|IntervalMinSeconds"] = "Attente la plus courte entre deux murmures pendant le portage.",
            ["4. Whisper|IntervalMaxSeconds"] = "Attente la plus longue entre deux murmures pendant le portage.",
            ["4. Whisper|NoiseRadius"] = "Les monstres à moins de ce nombre de mètres entendent chaque murmure et viennent voir. 0 coupe cet effet.",
            ["5. Fragile|Enabled"] = "Fragile : l'objet perd de la valeur chaque seconde où on le tient.",
            ["5. Fragile|LossPercentPerSecond"] = "Valeur perdue par seconde de prise, en pourcentage de sa valeur complète (maudite).",
            ["5. Fragile|FloorPercent"] = "La malédiction seule ne fait jamais descendre la valeur sous ce pourcentage, elle ne détruit donc jamais l'objet (les chutes et les chocs, si).",
            ["6. Visuals|AuraEnabled"] = "Affiche une légère aura violette autour des objets maudits (réglage local ; il faut le mod de ton côté).",
            ["6. Visuals|AuraVisibleDistance"] = "L'aura n'apparaît qu'à cette distance ou moins : il faut regarder de près.",
            ["6. Visuals|AuraIntensity"] = "Luminosité de l'aura.",
            ["6. Visuals|RevealCurseWhenHeld"] = "Montre quelle malédiction porte un objet quand tu le tiens (réglage local).",
            ["7. Developer|DevMenuEnabled"] = "Active le menu de dev / test (hôte seulement). Il peut maudire et lever les malédictions : laisse-le coupé en partie normale.",
            ["7. Developer|DevMenuKey"] = "Touche qui ouvre ou ferme le menu de test. F9 reste libre pour le Sokenzane Dev Hub.",
        };
    }
}
