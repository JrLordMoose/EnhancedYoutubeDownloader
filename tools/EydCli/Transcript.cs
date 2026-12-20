using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eyd;

internal sealed record Segment(double Start, double End, string Text);

/// <summary>Turns a VTT file into timestamped segments (YouTube's rolling auto-captions are de-duplicated).</summary>
internal static partial class Transcript
{
    public static List<Segment> ParseVtt(string path)
    {
        var segments = new List<Segment>();
        var blocks = Regex.Split(File.ReadAllText(path).Replace("\r\n", "\n"), @"\n\s*\n");
        string? lastLine = null;
        foreach (var block in blocks)
        {
            var lines = block.Split('\n');
            var timing = Array.FindIndex(lines, l => l.Contains("-->", StringComparison.Ordinal));
            if (timing < 0)
                continue;
            var m = TimingRegex().Match(lines[timing]);
            if (!m.Success)
                continue;
            var start = ToSeconds(m.Groups[1].Value);
            var end = ToSeconds(m.Groups[2].Value);
            foreach (var raw in lines.Skip(timing + 1))
            {
                var text = WebUtility.HtmlDecode(TagRegex().Replace(raw, string.Empty)).Trim();
                if (text.Length == 0 || text == lastLine)
                    continue;
                segments.Add(new Segment(Math.Round(start, 3), Math.Round(end, 3), text));
                lastLine = text;
            }
        }
        return segments;
    }

    /// <summary>Writes .json and .txt next to outBase; returns their paths.</summary>
    public static (string Json, string Txt) Write(List<Segment> segments, string outBase, string language, JsonObject source)
    {
        var json = new JsonObject
        {
            ["source"] = source.DeepClone(),
            ["language"] = language,
            ["segments"] = new JsonArray(segments
                .Select(s => (JsonNode)new JsonObject { ["start"] = s.Start, ["end"] = s.End, ["text"] = s.Text })
                .ToArray()),
        };
        var jsonPath = outBase + ".json";
        File.WriteAllText(jsonPath, json.ToJsonString(Program.JsonOptions));

        var sb = new StringBuilder();
        foreach (var s in segments)
            sb.Append('[').Append(Media.Clock(s.Start)).Append("] ").AppendLine(s.Text);
        var txtPath = outBase + ".txt";
        File.WriteAllText(txtPath, sb.ToString());
        return (jsonPath, txtPath);
    }

    private static double ToSeconds(string t)
    {
        var parts = t.Split(':');
        double s = 0;
        foreach (var p in parts)
            s = s * 60 + double.Parse(p, CultureInfo.InvariantCulture);
        return s;
    }

    [GeneratedRegex(@"((?:\d+:)?\d+:\d+\.\d+)\s*-->\s*((?:\d+:)?\d+:\d+\.\d+)")]
    private static partial Regex TimingRegex();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex TagRegex();
}
