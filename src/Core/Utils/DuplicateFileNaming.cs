using System.Text.RegularExpressions;

namespace EnhancedYoutubeDownloader.Core.Utils;

/// <summary>
/// File names for "Keep both (save as a new copy)": "[Video name] (N).[ext]" where N is the
/// highest existing number for that name plus one. Gaps are never filled, the extension is
/// kept, and an existing file is never overwritten.
/// </summary>
public static class DuplicateFileNaming
{
    /// <summary>Next copy path, looking at the files that are on disk now.</summary>
    public static string GetNextCopyPath(string requestedPath, Func<string, bool>? isTaken = null)
    {
        var directory = Path.GetDirectoryName(requestedPath) ?? string.Empty;
        var existing = Directory.Exists(directory)
            ? Directory.EnumerateFiles(directory).Select(Path.GetFileName).OfType<string>()
            : Enumerable.Empty<string>();

        return GetNextCopyPath(
            requestedPath,
            existing,
            path => File.Exists(path) || (isTaken?.Invoke(path) ?? false)
        );
    }

    /// <summary>
    /// Next copy path given the file names in the folder (pure, for tests).
    /// <paramref name="isTaken"/> is a final safety check so a copy never lands on a used name.
    /// </summary>
    public static string GetNextCopyPath(
        string requestedPath,
        IEnumerable<string> existingFileNames,
        Func<string, bool>? isTaken = null
    )
    {
        var directory = Path.GetDirectoryName(requestedPath) ?? string.Empty;
        var name = Path.GetFileNameWithoutExtension(requestedPath);
        var extension = Path.GetExtension(requestedPath);

        // "Name (12).ext" for this exact name and extension. The name is escaped, so titles
        // that already contain parentheses, e.g. "Song (Live)", are matched literally.
        var numbered = new Regex(
            "^" + Regex.Escape(name) + @" \((\d+)\)" + Regex.Escape(extension) + "$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );

        var highest = 0;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var fileName in existingFileNames)
        {
            names.Add(fileName);
            var match = numbered.Match(fileName);
            if (match.Success && int.TryParse(match.Groups[1].Value, out var n) && n > highest)
                highest = n;
        }

        var next = highest + 1;
        string candidate;
        do
        {
            candidate = Path.Combine(directory, $"{name} ({next}){extension}");
            next++;
        } while (names.Contains(Path.GetFileName(candidate)) || (isTaken?.Invoke(candidate) ?? false));

        return candidate;
    }
}
