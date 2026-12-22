using System.Text;
using System.Text.RegularExpressions;

namespace ColorPalette;

static class TextLoader
{
    public static string Load(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);

        try
        {
            return new UTF8Encoding(false, true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(1251).GetString(bytes);
        }
    }

    public static IEnumerable<string> GetWords(string text)
    {
        string cleaned = text.ToLower().Replace('ё', 'е');

        return Regex.Matches(cleaned, @"\b[\p{IsCyrillic}a-z]+\b")
            .Select(match => match.Value);
    }
}
