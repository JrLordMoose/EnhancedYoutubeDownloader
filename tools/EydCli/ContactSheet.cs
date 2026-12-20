using SkiaSharp;

namespace Eyd;

/// <summary>
/// Grid images of extracted frames. Every tile is labelled with its frame number and time,
/// and the header gives the real fps from ffprobe, so frames can be counted off the sheet.
/// </summary>
internal static class ContactSheet
{
    public static List<string> Build(
        IReadOnlyList<FrameInfo> frames, string outBase, string title, string url, VideoProbe probe,
        string mode, double clipStart, int cols, int tileWidth, int perSheet)
    {
        var sheets = new List<string>();
        if (frames.Count == 0)
            return sheets;

        cols = Math.Clamp(Math.Min(cols, frames.Count), 1, 12);
        tileWidth = Math.Clamp(tileWidth, 120, 1280);
        perSheet = Math.Max(cols, perSheet);
        var aspect = probe.Width > 0 && probe.Height > 0 ? (double)probe.Height / probe.Width : 9 / 16.0;
        var imgH = (int)Math.Round(tileWidth * aspect);
        const int labelH = 26, gap = 6, headerH = 64, margin = 10;
        var total = (frames.Count + perSheet - 1) / perSheet;

        using var titleFont = new SKFont(SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold), 18);
        using var infoFont = new SKFont(SKTypeface.FromFamilyName("Segoe UI"), 14);
        using var labelFont = new SKFont(SKTypeface.FromFamilyName("Consolas", SKFontStyle.Bold), 15);
        using var white = new SKPaint { Color = SKColors.White, IsAntialias = true };
        using var grey = new SKPaint { Color = new SKColor(0xB0, 0xB0, 0xB0), IsAntialias = true };
        using var yellow = new SKPaint { Color = new SKColor(0xF9, 0xA8, 0x25), IsAntialias = true };
        using var labelBg = new SKPaint { Color = new SKColor(0, 0, 0, 200) };
        using var keyMark = new SKPaint { Color = new SKColor(0xF9, 0xA8, 0x25) };
        using var sampling = new SKPaint { IsAntialias = true };

        for (var s = 0; s < total; s++)
        {
            var chunk = frames.Skip(s * perSheet).Take(perSheet).ToList();
            var rows = (chunk.Count + cols - 1) / cols;
            var width = margin * 2 + cols * tileWidth + (cols - 1) * gap;
            var height = headerH + margin + rows * (imgH + labelH) + (rows - 1) * gap + margin;

            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var c = surface.Canvas;
            c.Clear(new SKColor(0x1E, 0x1E, 0x1E));

            c.DrawText(Trim(title, titleFont, width - 2 * margin - 140), margin, 26, titleFont, white);
            c.DrawText($"sheet {s + 1}/{total}", width - margin - 110, 26, infoFont, grey);
            var info =
                $"fps {probe.Fps:0.###} ({probe.FpsRational})  avg {probe.AvgFps:0.###}  ·  {probe.Width}x{probe.Height}  ·  " +
                $"clip starts at {Media.Clock(clipStart)} in source  ·  frames: {mode}  ·  # = frame in clip, t = clip time, src = source time + source frame";
            c.DrawText(Trim(info, infoFont, width - 2 * margin), margin, 46, infoFont, grey);
            c.DrawText(Trim(url, infoFont, width - 2 * margin), margin, 62, infoFont, grey);

            for (var i = 0; i < chunk.Count; i++)
            {
                var f = chunk[i];
                var x = margin + i % cols * (tileWidth + gap);
                var y = headerH + margin + i / cols * (imgH + labelH + gap);
                using (var bmp = SKBitmap.Decode(f.Path))
                {
                    if (bmp is not null)
                    {
                        using var scaled = bmp.Resize(new SKImageInfo(tileWidth, imgH), SKFilterQuality.High);
                        c.DrawBitmap(scaled ?? bmp, new SKRect(x, y, x + tileWidth, y + imgH), sampling);
                    }
                }
                c.DrawRect(x, y + imgH, tileWidth, labelH, labelBg);
                if (f.Key)
                    c.DrawRect(x, y + imgH, 5, labelH, keyMark);
                var label = $"#{f.Index}  t {Media.Clock(f.Time)}  src {Media.Clock(f.SourceTime)} f{f.SourceFrame}";
                c.DrawText(Trim(label, labelFont, tileWidth - 12), x + 9, y + imgH + 19, labelFont, f.Key ? yellow : white);
            }

            var path = total == 1 ? $"{outBase}.png" : $"{outBase}_{s + 1:D2}.png";
            using var data = surface.Snapshot().Encode(SKEncodedImageFormat.Png, 90);
            using (var fs = File.Create(path))
                data.SaveTo(fs);
            sheets.Add(path);
        }
        return sheets;
    }

    private static string Trim(string text, SKFont font, float max)
    {
        using var measure = new SKPaint(font);
        if (measure.MeasureText(text) <= max)
            return text;
        while (text.Length > 1 && measure.MeasureText(text + "…") > max)
            text = text[..^1];
        return text + "…";
    }
}
