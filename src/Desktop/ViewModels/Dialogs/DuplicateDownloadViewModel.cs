using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Framework;
using EnhancedYoutubeDownloader.Shared.Models;

namespace EnhancedYoutubeDownloader.ViewModels.Dialogs;

/// <summary>
/// "This video is already in your folder": Replace existing video / Keep both, with
/// "Remember my choice" and a link to Settings › Advanced › Duplicate Downloads.
/// </summary>
public partial class DuplicateDownloadViewModel : DialogViewModelBase
{
    /// <summary>File names that already exist (one for a single video, several for a batch).</summary>
    public IReadOnlyList<string> ExistingFileNames { get; init; } = new List<string>();

    public string Folder { get; init; } = string.Empty;

    /// <summary>"2 of 3" when a bulk batch asks about several files one at a time.</summary>
    public string? Counter { get; init; }

    public string Title =>
        ExistingFileNames.Count == 1
            ? (
                Counter == null
                    ? "This video is already in your folder"
                    : $"Already in your folder ({Counter})"
            )
            : $"{ExistingFileNames.Count} of these videos are already in your folder";

    public string Message =>
        ExistingFileNames.Count == 1
            ? $"\"{ExistingFileNames[0]}\" already exists in:\n{Folder}"
            : $"These files already exist in:\n{Folder}\n\n"
                + string.Join("\n", ExistingFileNames.Take(5).Select(n => "•  " + n))
                + (
                    ExistingFileNames.Count > 5
                        ? $"\n…and {ExistingFileNames.Count - 5} more"
                        : string.Empty
                );

    public string KeepBothText =>
        ExistingFileNames.Count == 1
            ? "Keep both (save as a new copy)"
            : "Keep both (save as new copies)";

    public string ReplaceText =>
        ExistingFileNames.Count == 1 ? "Replace existing video" : "Replace existing videos";

    [ObservableProperty]
    private bool _rememberChoice;

    /// <summary>The user's choice, or null if they canceled or opened Settings.</summary>
    public DuplicateDownloadAction? Choice { get; private set; }

    /// <summary>True when the user clicked the link to the Duplicate Downloads setting.</summary>
    public bool OpenSettingsRequested { get; private set; }

    [RelayCommand]
    private void Replace()
    {
        Choice = DuplicateDownloadAction.Replace;
        Close(true);
    }

    [RelayCommand]
    private void KeepBoth()
    {
        Choice = DuplicateDownloadAction.KeepBoth;
        Close(true);
    }

    public string RenameText =>
        ExistingFileNames.Count == 1 ? "Rename and save…" : "Rename and save each…";

    [RelayCommand]
    private void Rename()
    {
        Choice = DuplicateDownloadAction.Rename;
        Close(true);
    }

    [RelayCommand]
    private void OpenSettings()
    {
        OpenSettingsRequested = true;
        Close(false);
    }

    [RelayCommand]
    private void Cancel() => Close(false);
}
