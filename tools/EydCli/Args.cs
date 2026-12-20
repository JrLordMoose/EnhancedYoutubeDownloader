using System.Globalization;

namespace Eyd;

/// <summary>
/// "eyd command input words... --key value --flag". Also accepts key=value words
/// (res=1080 start=1:20 frames=keyframes audio-only), the same parameters as the EYD: shortcut.
/// </summary>
internal sealed class Args
{
    private static readonly HashSet<string> Flags =
    [
        "audio-only", "subs", "sheet", "no-cache", "full", "first", "no-cookies", "no-gitignore", "help", "all",
    ];

    private static readonly HashSet<string> KeyWords =
    [
        "res", "fps", "start", "end", "frames", "out", "limit", "lang", "cookies", "browser", "cols",
        "tile", "per-sheet", "max-frames", "older-than", "max",
    ];

    private readonly Dictionary<string, string> _options = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _flags = new(StringComparer.OrdinalIgnoreCase);

    public string Command { get; }
    public string Input { get; }

    public Args(string[] argv)
    {
        Command = argv.Length > 0 ? argv[0].ToLowerInvariant() : "help";
        var words = new List<string>();
        for (var i = 1; i < argv.Length; i++)
        {
            var a = argv[i];
            if (a.StartsWith("--", StringComparison.Ordinal))
            {
                var key = a[2..];
                var eq = key.IndexOf('=');
                if (eq > 0)
                    _options[key[..eq]] = key[(eq + 1)..];
                else if (Flags.Contains(key))
                    _flags.Add(key);
                else if (i + 1 < argv.Length)
                    _options[key] = argv[++i];
                else
                    throw new EydException($"--{key} needs a value", 2);
                continue;
            }

            var e = a.IndexOf('=');
            if (e > 0 && KeyWords.Contains(a[..e]) && !a.Contains("://", StringComparison.Ordinal))
            {
                _options[a[..e]] = a[(e + 1)..];
                continue;
            }
            if (Flags.Contains(a) && a is not "first" and not "help" and not "all")
            {
                _flags.Add(a);
                continue;
            }
            words.Add(a);
        }
        Input = string.Join(' ', words).Trim();
    }

    public string? Get(string key) => _options.TryGetValue(key, out var v) && v.Length > 0 ? v : null;

    public bool Flag(string key) => _flags.Contains(key);

    public int? Int(string key)
    {
        if (Get(key) is not { } v)
            return null;
        v = v.TrimEnd('p', 'P');
        return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n > 0
            ? n
            : throw new EydException($"{key} must be a positive number", 2);
    }

    public double? Time(string key) => Get(key) is { } v ? ParseTime(v) : null;

    /// <summary>"80", "80.5", "1:20", "1:02:03.5", "1m20s", "90s".</summary>
    public static double ParseTime(string text)
    {
        var t = text.Trim().ToLowerInvariant();
        if (t.Contains('m') || t.EndsWith('s') || t.Contains('h'))
        {
            double total = 0;
            var num = string.Empty;
            foreach (var c in t)
            {
                if (char.IsDigit(c) || c == '.')
                {
                    num += c;
                    continue;
                }
                var value = double.Parse(num.Length > 0 ? num : "0", CultureInfo.InvariantCulture);
                total += c switch { 'h' => value * 3600, 'm' => value * 60, 's' => value, _ => throw Bad() };
                num = string.Empty;
            }
            return num.Length > 0 ? total + double.Parse(num, CultureInfo.InvariantCulture) : total;
        }

        var parts = t.Split(':');
        if (parts.Length > 3)
            throw Bad();
        double seconds = 0;
        foreach (var p in parts)
        {
            if (!double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) || v < 0)
                throw Bad();
            seconds = seconds * 60 + v;
        }
        return seconds;

        EydException Bad() => new($"Could not read the time \"{text}\" (use 80, 1:20 or 1m20s)", 2);
    }
}
