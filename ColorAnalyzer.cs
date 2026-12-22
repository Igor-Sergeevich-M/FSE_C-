using System.Drawing;
using System.Text.RegularExpressions;

namespace ColorPalette;

record ColorMention(string Word, Color Color);

static class ColorAnalyzer
{
    private const string Suffixes = "(н|нн|ов|ев|ян|оват|еват|еньк|ист)?";

    private const string Endings =
        "(ый|ий|ой|ая|яя|ое|ее|ые|ие|ого|его|ому|ему|ым|им|ую|юю|ою|ею|ых|их|ыми|ими|ом|ем|о|а|ы)";

    private static readonly Dictionary<string, Color> ColorMap = new()
    {
        { "красн", Color.Red },
        { "ал", Color.Crimson },
        { "багр", Color.DarkRed },
        { "зелен", Color.Green },
        { "изумруд", Color.MediumSeaGreen },
        { "малахит", Color.MediumSeaGreen },
        { "син", Color.Blue },
        { "голуб", Color.LightBlue },
        { "лазур", Color.LightSkyBlue },
        { "ультрамарин", Color.Blue },
        { "желт", Color.Yellow },
        { "золот", Color.Gold },
        { "лимон", Color.LemonChiffon },
        { "белоснежн", Color.White },
        { "бел", Color.White },
        { "черн", Color.Black },
        { "сер", Color.Gray },
        { "серебрист", Color.Silver },
        { "серебрян", Color.Silver },
        { "фиолетов", Color.Purple },
        { "лилов", Color.Purple },
        { "оранжев", Color.Orange },
        { "коричнев", Color.Brown },
        { "розов", Color.Pink },
        { "бирюз", Color.Turquoise }
    };

    private static readonly List<(Regex Pattern, Color Color)> Patterns = ColorMap
        .Select(pair => (new Regex($"^{pair.Key}{Suffixes}{Endings}$", RegexOptions.Compiled), pair.Value))
        .ToList();

    public static List<ColorMention> FindColors(string text)
    {
        return FindColors(TextLoader.GetWords(text));
    }

    public static List<ColorMention> FindColors(IEnumerable<string> words)
    {
        var mentions = new List<ColorMention>();

        foreach (string word in words)
        {
            if (TryGetColor(word, out Color color))
            {
                mentions.Add(new ColorMention(word, color));
            }
        }

        return mentions;
    }

    private static bool TryGetColor(string word, out Color color)
    {
        foreach (var (pattern, value) in Patterns)
        {
            if (pattern.IsMatch(word))
            {
                color = value;
                return true;
            }
        }

        color = Color.Empty;
        return false;
    }
}
