namespace EnhancedYoutubeDownloader.Shared.Models;

/// <summary>
/// What to do when a download's file name already exists in the save location
/// (Settings › Advanced › Duplicate Downloads).
/// </summary>
public enum DuplicateDownloadAction
{
    /// <summary>Ask every time (default).</summary>
    Ask = 0,

    /// <summary>Overwrite the existing file.</summary>
    Replace = 1,

    /// <summary>Save as a new copy: "Name (N).ext" with N = highest existing number + 1.</summary>
    KeepBoth = 2,

    /// <summary>Open a Save window in the folder so the user types a new name.</summary>
    Rename = 3,
}
