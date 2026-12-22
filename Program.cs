using System.Text;
using ColorPalette;

Console.OutputEncoding = Encoding.UTF8;

string[] files = args;

if (files.Length == 0)
{
    Console.Write("Путь к TXT файлу: ");
    files = new[] { (Console.ReadLine() ?? "").Trim('"', ' ') };
}

foreach (string file in files)
{
    if (!File.Exists(file))
    {
        Console.WriteLine($"Файл не найден: {file}");
        continue;
    }

    var mentions = ColorAnalyzer.FindColors(TextLoader.Load(file));
    string output = Path.ChangeExtension(file, ".png");

    PaletteRenderer.Save(mentions, output);

    Console.WriteLine($"\n{Path.GetFileName(file)}: найдено упоминаний цвета — {mentions.Count}");

    foreach (var group in mentions.GroupBy(m => m.Color).OrderByDescending(g => g.Count()))
    {
        Console.WriteLine($"  {group.Key.Name}: {group.Count()}");
    }

    Console.WriteLine($"Изображение сохранено: {output}");
}
