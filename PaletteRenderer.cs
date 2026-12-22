using System.Drawing;
using System.Drawing.Imaging;

namespace ColorPalette;

static class PaletteRenderer
{
    private const int DefaultCellSize = 20;
    private const int Gap = 2;

    public static void Save(IReadOnlyList<ColorMention> mentions, string path)
    {
        Save(mentions, path, DefaultCellSize);
    }

    public static void Save(IReadOnlyList<ColorMention> mentions, string path, int cellSize)
    {
        int columns = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(mentions.Count)));
        int rows = Math.Max(1, (int)Math.Ceiling((double)mentions.Count / columns));
        int step = cellSize + Gap;

        using var bitmap = new Bitmap(columns * step + Gap, rows * step + Gap);
        using var graphics = Graphics.FromImage(bitmap);
        using var border = new Pen(Color.DimGray);

        graphics.Clear(Color.Gainsboro);

        for (int i = 0; i < mentions.Count; i++)
        {
            var cell = new Rectangle(
                Gap + i % columns * step,
                Gap + i / columns * step,
                cellSize,
                cellSize);

            using var brush = new SolidBrush(mentions[i].Color);
            graphics.FillRectangle(brush, cell);
            graphics.DrawRectangle(border, cell);
        }

        bitmap.Save(path, ImageFormat.Png);
    }
}
