using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Core.Utils;
using EnhancedYoutubeDownloader.Framework;
using EnhancedYoutubeDownloader.Shared.Models;
using YoutubeExplode.Videos;

namespace EnhancedYoutubeDownloader.ViewModels.Dialogs;

/// <summary>How a bulk card resolves "the file is already in this folder".</summary>
public enum BulkDuplicateChoice
{
    None,
    Replace,
    KeepBoth,
    Rename,
    DeleteExisting,
}

/// <summary>One video card in the Bulk Download dialog, with its own settings.</summary>
public partial class BulkVideoItemViewModel : ObservableObject
{
    public const string QualitySetting = "Quality";
    public const string FormatSetting = "Format";
    public const string SubtitlesSetting = "Download Subtitles";
    public const string TagsSetting = "Inject Metadata Tags";
    public const string FolderSetting = "Save Location";

    private readonly DialogManager? _dialogManager;
    private bool _suppress;

    /// <summary>Raised when the user changes a setting: (card, setting name, display value).</summary>
    public event Action<BulkVideoItemViewModel, string, string>? SettingChanged;

    /// <summary>Raised when the card's target file changes (duplicate state may change).</summary>
    public event Action? PathChanged;

    public BulkVideoItemViewModel()
    {
        SourceUrl = string.Empty;
    }

    public BulkVideoItemViewModel(
        DialogManager dialogManager,
        IVideo? video,
        string sourceUrl,
        PlatformType platform,
        string? loadError = null,
        string? sourceNote = null
    )
    {
        _dialogManager = dialogManager;
        Video = video;
        SourceUrl = sourceUrl;
        Platform = platform;
        LoadError = loadError;
        SourceNote = sourceNote;
    }

    public IVideo? Video { get; }
    public string SourceUrl { get; }
    public PlatformType Platform { get; }
    public string? LoadError { get; }
    public string? SourceNote { get; }

    public bool IsLoaded => Video != null && LoadError == null;
    public bool HasLoadError => !IsLoaded;
    public bool HasSourceNote => !string.IsNullOrWhiteSpace(SourceNote);

    public string Title => Video?.Title ?? SourceUrl;
    public string Channel => Video?.Author?.ChannelTitle ?? string.Empty;

    public string Duration =>
        Video?.Duration is { } d
            ? d.TotalHours >= 1
                ? d.ToString(@"h\:mm\:ss")
                : d.ToString(@"m\:ss")
            : string.Empty;

    public string ChannelAndDuration =>
        string.Join(" • ", new[] { Channel, Duration }.Where(s => !string.IsNullOrWhiteSpace(s)));

    public string? ThumbnailUrl =>
        Video?.Thumbnails?.OrderByDescending(t => t.Resolution.Area).FirstOrDefault()?.Url;

    /// <summary>Same text as the badge on the main screen's download cards.</summary>
    public string PlatformDisplayName =>
        Platform switch
        {
            PlatformType.YouTube => "YouTube",
            PlatformType.TikTok => "TikTok",
            PlatformType.Instagram => "Instagram",
            PlatformType.Twitter => "Twitter",
            PlatformType.Generic => "Web",
            _ => "Web",
        };

    private string Host =>
        Uri.TryCreate(SourceUrl, UriKind.Absolute, out var uri)
            ? uri.Host.ToLowerInvariant()
            : string.Empty;

    /// <summary>Instagram, Reddit and Vimeo usually need a cookies.txt sign-in.</summary>
    public bool NeedsSignIn =>
        Platform == PlatformType.Instagram || Host.Contains("reddit.") || Host.Contains("vimeo.");

    /// <summary>SoundCloud and similar give audio only.</summary>
    public bool IsAudioSource => Host.Contains("soundcloud.");

    // ---------------- Settings ----------------

    public IReadOnlyList<string> QualityOptions { get; } =
        new[]
        {
            "Best Quality",
            "1080p (Full HD)",
            "720p (HD)",
            "480p (SD)",
            "360p",
            "Audio Only (Best)",
        };

    public IReadOnlyList<string> FormatOptions { get; } = new[] { "MP4", "WebM", "MP3" };

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(IsAudioOnly),
        nameof(CanSubtitles),
        nameof(SubtitlesNote),
        nameof(HasSubtitlesNote)
    )]
    private string _selectedQuality = "Best Quality";

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(IsAudioOnly),
        nameof(CanSubtitles),
        nameof(SubtitlesNote),
        nameof(HasSubtitlesNote),
        nameof(CanTags),
        nameof(TagsNote),
        nameof(HasTagsNote)
    )]
    private string _selectedFormat = "MP4";

    [ObservableProperty]
    private bool _downloadSubtitles;

    [ObservableProperty]
    private bool _injectTags;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FileName), nameof(Folder))]
    private string _filePath = string.Empty;

    /// <summary>True while "Save all videos to one folder" is on (own location is locked).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEditLocation))]
    private bool _usesBatchFolder;

    public string FileName => Path.GetFileName(FilePath);
    public string Folder => Path.GetDirectoryName(FilePath) ?? string.Empty;

    public bool IsAudioOnly =>
        SelectedQuality.StartsWith("Audio Only", StringComparison.Ordinal)
        || SelectedFormat == "MP3";

    public bool CanChangeQualityAndFormat => IsLoaded && !IsAudioSource;
    public bool CanSubtitles => IsLoaded && !IsAudioOnly;
    public bool CanTags => IsLoaded && SelectedFormat != "WebM";
    public bool CanEditLocation => IsLoaded && !UsesBatchFolder;

    public string? QualityNote => IsAudioSource ? "Audio-only source: saved as MP3" : null;
    public bool HasQualityNote => QualityNote != null;
    public string? SubtitlesNote =>
        IsLoaded && IsAudioOnly ? "Subtitles aren't added to audio files" : null;
    public bool HasSubtitlesNote => SubtitlesNote != null;
    public string? TagsNote =>
        IsLoaded && SelectedFormat == "WebM" ? "Tags aren't supported for WebM" : null;
    public bool HasTagsNote => TagsNote != null;

    /// <summary>File extension the download will actually have ("Audio Only" always saves .mp3).</summary>
    public string Extension => IsAudioOnly ? "mp3" : SelectedFormat.ToLowerInvariant();

    /// <summary>Sets the starting values without raising "apply to all".</summary>
    public void Initialize(
        string quality,
        string format,
        bool subtitles,
        bool tags,
        string filePath
    )
    {
        _suppress = true;
        try
        {
            SelectedQuality = IsAudioSource ? "Audio Only (Best)" : quality;
            SelectedFormat = IsAudioSource ? "MP3" : format;
            DownloadSubtitles = subtitles;
            InjectTags = tags;
            FilePath = Path.ChangeExtension(filePath, "." + Extension);
        }
        finally
        {
            _suppress = false;
        }
        RefreshDuplicate();
    }

    /// <summary>Applies a value copied from another card ("Apply to all").</summary>
    public void ApplyFrom(string setting, BulkVideoItemViewModel source)
    {
        _suppress = true;
        try
        {
            switch (setting)
            {
                case QualitySetting when CanChangeQualityAndFormat:
                    SelectedQuality = source.SelectedQuality;
                    break;
                case FormatSetting when CanChangeQualityAndFormat:
                    SelectedFormat = source.SelectedFormat;
                    break;
                case SubtitlesSetting when CanSubtitles:
                    DownloadSubtitles = source.DownloadSubtitles;
                    break;
                case TagsSetting when CanTags:
                    InjectTags = source.InjectTags;
                    break;
                case FolderSetting when CanEditLocation:
                    MoveToFolder(source.Folder);
                    break;
            }
        }
        finally
        {
            _suppress = false;
        }
    }

    /// <summary>Same file name, different folder.</summary>
    public void MoveToFolder(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            return;
        FilePath = Path.Combine(folder, FileName);
    }

    partial void OnSelectedQualityChanged(string value)
    {
        UpdateExtension();
        Raise(QualitySetting, value);
    }

    partial void OnSelectedFormatChanged(string value)
    {
        UpdateExtension();
        Raise(FormatSetting, value);
    }

    partial void OnDownloadSubtitlesChanged(bool value) =>
        Raise(SubtitlesSetting, value ? "On" : "Off");

    partial void OnInjectTagsChanged(bool value) => Raise(TagsSetting, value ? "On" : "Off");

    partial void OnFilePathChanged(string value)
    {
        RefreshDuplicate();
        PathChanged?.Invoke();
    }

    private void UpdateExtension()
    {
        if (string.IsNullOrWhiteSpace(FilePath))
            return;
        var wasSuppressed = _suppress;
        _suppress = true;
        FilePath = Path.ChangeExtension(FilePath, "." + Extension);
        _suppress = wasSuppressed;
    }

    private void Raise(string setting, string value)
    {
        if (!_suppress)
            SettingChanged?.Invoke(this, setting, value);
    }

    [RelayCommand]
    private async Task BrowseAsync()
    {
        if (_dialogManager == null || !CanEditLocation)
            return;

        var chosen = await _dialogManager.PromptSaveFilePathAsync(
            FileName,
            new Dictionary<string, string[]>
            {
                { $"{Extension.ToUpperInvariant()} file", new[] { "." + Extension } },
            },
            Folder,
            "Choose where to save this video"
        );
        if (string.IsNullOrWhiteSpace(chosen))
            return;

        FilePath = Path.ChangeExtension(chosen, "." + Extension);
        Raise(FolderSetting, Folder);
    }

    // ---------------- Already in this folder ----------------

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeedsDuplicateChoice), nameof(HasDuplicateResolved))]
    private bool _isDuplicate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(NeedsDuplicateChoice),
        nameof(HasDuplicateResolved),
        nameof(DuplicateResolvedText)
    )]
    private BulkDuplicateChoice _duplicateChoice = BulkDuplicateChoice.None;

    [ObservableProperty]
    private bool _isRenaming;

    [ObservableProperty]
    private string _renameText = string.Empty;

    [ObservableProperty]
    private string? _renameError;

    /// <summary>Full path chosen through "Rename…".</summary>
    public string? RenamedPath { get; private set; }

    public bool NeedsDuplicateChoice =>
        IsLoaded && IsDuplicate && DuplicateChoice == BulkDuplicateChoice.None && !IsRenaming;
    public bool HasDuplicateResolved =>
        IsLoaded && IsDuplicate && DuplicateChoice != BulkDuplicateChoice.None;

    /// <summary>The copy name "Keep both" would use, e.g. "Video (3).mp4".</summary>
    public string KeepBothName =>
        IsDuplicate
            ? Path.GetFileName(DuplicateFileNaming.GetNextCopyPath(FilePath))
            : string.Empty;

    public string DuplicateResolvedText =>
        DuplicateChoice switch
        {
            BulkDuplicateChoice.Replace => "✓ Will replace the existing file",
            BulkDuplicateChoice.KeepBoth => $"✓ Will save as {KeepBothName}",
            BulkDuplicateChoice.Rename => $"✓ Will save as {Path.GetFileName(RenamedPath)}",
            BulkDuplicateChoice.DeleteExisting =>
                "✓ Existing file goes to the Recycle Bin, then saves with this name",
            _ => string.Empty,
        };

    public void RefreshDuplicate()
    {
        // The target changed, so any earlier choice was about a different file: ask again
        DuplicateChoice = BulkDuplicateChoice.None;
        RenamedPath = null;
        IsRenaming = false;
        IsDuplicate = IsLoaded && !string.IsNullOrWhiteSpace(FilePath) && File.Exists(FilePath);
        OnPropertyChanged(nameof(KeepBothName));
        OnPropertyChanged(nameof(DuplicateResolvedText));
        OnPropertyChanged(nameof(NeedsDuplicateChoice));
        PathChanged?.Invoke();
    }

    [RelayCommand]
    private void ChooseReplace() => SetChoice(BulkDuplicateChoice.Replace);

    [RelayCommand]
    private void ChooseKeepBoth() => SetChoice(BulkDuplicateChoice.KeepBoth);

    [RelayCommand]
    private void ChooseDeleteExisting() => SetChoice(BulkDuplicateChoice.DeleteExisting);

    [RelayCommand]
    private void StartRename()
    {
        RenameText = Path.GetFileNameWithoutExtension(KeepBothName);
        RenameError = null;
        IsRenaming = true;
        OnPropertyChanged(nameof(NeedsDuplicateChoice));
    }

    [RelayCommand]
    private void ConfirmRename()
    {
        var name = (RenameText ?? string.Empty).Trim();
        if (name.EndsWith("." + Extension, StringComparison.OrdinalIgnoreCase))
            name = name[..^(Extension.Length + 1)];

        if (name.Length == 0)
        {
            RenameError = "Type a name";
            return;
        }
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            RenameError = "A file name can't contain \\ / : * ? \" < > |";
            return;
        }

        var target = Path.Combine(Folder, $"{name}.{Extension}");
        if (File.Exists(target))
        {
            RenameError = "That name is already in this folder";
            return;
        }

        RenamedPath = target;
        RenameError = null;
        IsRenaming = false;
        SetChoice(BulkDuplicateChoice.Rename);
    }

    [RelayCommand]
    private void CancelRename()
    {
        IsRenaming = false;
        RenameError = null;
        OnPropertyChanged(nameof(NeedsDuplicateChoice));
    }

    [RelayCommand]
    private void ChangeDuplicateChoice()
    {
        RenamedPath = null;
        SetChoice(BulkDuplicateChoice.None);
    }

    private void SetChoice(BulkDuplicateChoice choice)
    {
        DuplicateChoice = choice;
        OnPropertyChanged(nameof(NeedsDuplicateChoice));
        PathChanged?.Invoke();
    }
}
