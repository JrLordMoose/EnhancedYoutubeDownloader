using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Core.Utils;
using EnhancedYoutubeDownloader.Framework;

namespace EnhancedYoutubeDownloader.ViewModels.Dialogs;

/// <summary>
/// Bulk Download: one card per video with its own settings, an "Apply this change to all?"
/// prompt (inline, never a second dialog), and an optional single folder for the whole batch.
/// </summary>
public partial class BulkDownloadViewModel : DialogViewModelBase
{
    private readonly DialogManager? _dialogManager;
    private readonly Dictionary<BulkVideoItemViewModel, string> _pathsBeforeBatchFolder = new();

    public BulkDownloadViewModel() { }

    public BulkDownloadViewModel(
        DialogManager dialogManager,
        IEnumerable<BulkVideoItemViewModel> items,
        IEnumerable<FlaggedEntry> flagged,
        int duplicatesRemoved,
        string defaultFolder
    )
    {
        _dialogManager = dialogManager;
        foreach (var item in items)
            Add(item);
        foreach (var entry in flagged)
            Flagged.Add(entry);
        DuplicatesRemoved = duplicatesRemoved;
        BatchFolder = defaultFolder;
        NewFolderName = $"Bulk download {DateTime.Now:yyyy-MM-dd}";
        Items.CollectionChanged += (_, _) => RefreshCounts();
        RefreshCounts();
    }

    public ObservableCollection<BulkVideoItemViewModel> Items { get; } = new();

    public ObservableCollection<FlaggedEntry> Flagged { get; } = new();

    public int DuplicatesRemoved { get; }

    // ---------------- Header / counts ----------------

    public int DownloadableCount => Items.Count(i => i.IsLoaded);

    public string HeaderText =>
        $"Bulk Download ({DownloadableCount} video{(DownloadableCount == 1 ? "" : "s")})";

    public string DownloadAllText => $"Download All ({DownloadableCount})";

    public bool CanDownloadAll => DownloadableCount > 0 && !IsPromptVisible;

    public int UnresolvedDuplicates =>
        Items.Count(i => i.NeedsDuplicateChoice || (i.IsRenaming && i.IsDuplicate));

    public string DuplicatesText =>
        UnresolvedDuplicates == 1
            ? "1 video is already in its folder: choose what to do on its card (or you'll be asked after Download All)"
            : $"{UnresolvedDuplicates} videos are already in their folders: choose what to do on each card (or you'll be asked after Download All)";

    public bool HasUnresolvedDuplicates => UnresolvedDuplicates > 0;

    public string NoticeText
    {
        get
        {
            var parts = new List<string>();
            if (DuplicatesRemoved > 0)
                parts.Add(
                    $"{DuplicatesRemoved} repeated link{(DuplicatesRemoved == 1 ? "" : "s")} removed"
                );
            var failed = Items.Count(i => !i.IsLoaded);
            if (Flagged.Count + failed > 0)
                parts.Add(
                    $"{Flagged.Count + failed} link{(Flagged.Count + failed == 1 ? "" : "s")} flagged"
                );
            return string.Join(" · ", parts);
        }
    }

    public bool HasNotice => NoticeText.Length > 0;
    public bool HasFlagged => Flagged.Count > 0;

    [ObservableProperty]
    private bool _showFlagged;

    private void RefreshCounts()
    {
        OnPropertyChanged(nameof(DownloadableCount));
        OnPropertyChanged(nameof(HeaderText));
        OnPropertyChanged(nameof(DownloadAllText));
        OnPropertyChanged(nameof(CanDownloadAll));
        OnPropertyChanged(nameof(UnresolvedDuplicates));
        OnPropertyChanged(nameof(DuplicatesText));
        OnPropertyChanged(nameof(HasUnresolvedDuplicates));
        OnPropertyChanged(nameof(NoticeText));
        OnPropertyChanged(nameof(HasNotice));
        DownloadAllCommand.NotifyCanExecuteChanged();
    }

    private void Add(BulkVideoItemViewModel item)
    {
        item.SettingChanged += OnCardSettingChanged;
        item.PathChanged += RefreshCounts;
        Items.Add(item);
    }

    [RelayCommand]
    private void Remove(BulkVideoItemViewModel item)
    {
        item.SettingChanged -= OnCardSettingChanged;
        item.PathChanged -= RefreshCounts;
        Items.Remove(item);
        _pathsBeforeBatchFolder.Remove(item);
        if (_pendingSource == item)
            DismissPrompt();
    }

    // ---------------- "Apply this change to all videos?" ----------------

    /// <summary>"Ask to apply changes to all": on for every new batch, off after Skip.</summary>
    [ObservableProperty]
    private bool _isApplyPromptEnabled = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanDownloadAll))]
    [NotifyCanExecuteChangedFor(nameof(DownloadAllCommand))]
    private bool _isPromptVisible;

    [ObservableProperty]
    private string _promptChangeText = string.Empty;

    private BulkVideoItemViewModel? _pendingSource;
    private string? _pendingSetting;

    private void OnCardSettingChanged(BulkVideoItemViewModel card, string setting, string value)
    {
        RefreshCounts();
        if (!IsApplyPromptEnabled || Items.Count < 2)
            return;

        _pendingSource = card;
        _pendingSetting = setting;
        PromptChangeText = $"{setting} → {value}  (on \"{Shorten(card.Title)}\")";
        IsPromptVisible = true;
    }

    [RelayCommand]
    private void ApplyToAll()
    {
        if (_pendingSource != null && _pendingSetting != null)
        {
            foreach (var item in Items.Where(i => i != _pendingSource && i.IsLoaded))
                item.ApplyFrom(_pendingSetting, _pendingSource);
        }
        DismissPrompt();
    }

    /// <summary>Keep the change on that video only and stop asking for the rest of this batch.</summary>
    [RelayCommand]
    private void Skip()
    {
        IsApplyPromptEnabled = false;
        DismissPrompt();
    }

    private void DismissPrompt()
    {
        _pendingSource = null;
        _pendingSetting = null;
        IsPromptVisible = false;
        RefreshCounts();
    }

    private static string Shorten(string text) => text.Length <= 40 ? text : text[..37] + "…";

    // ---------------- "Save all videos to one folder" ----------------

    [ObservableProperty]
    private bool _useBatchFolder;

    [ObservableProperty]
    private string _batchFolder = string.Empty;

    [ObservableProperty]
    private bool _isCreatingFolder;

    [ObservableProperty]
    private string _newFolderName = string.Empty;

    [ObservableProperty]
    private string? _folderError;

    partial void OnUseBatchFolderChanged(bool value)
    {
        if (value)
        {
            _pathsBeforeBatchFolder.Clear();
            foreach (var item in Items.Where(i => i.IsLoaded))
            {
                _pathsBeforeBatchFolder[item] = item.FilePath;
                item.UsesBatchFolder = true;
                item.MoveToFolder(BatchFolder);
            }
        }
        else
        {
            foreach (var item in Items)
            {
                item.UsesBatchFolder = false;
                if (_pathsBeforeBatchFolder.TryGetValue(item, out var previous))
                    item.MoveToFolder(Path.GetDirectoryName(previous) ?? item.Folder);
            }
            _pathsBeforeBatchFolder.Clear();
            IsCreatingFolder = false;
        }
        RefreshCounts();
    }

    partial void OnBatchFolderChanged(string value)
    {
        if (!UseBatchFolder || string.IsNullOrWhiteSpace(value))
            return;
        foreach (var item in Items.Where(i => i.IsLoaded))
            item.MoveToFolder(value);
        RefreshCounts();
    }

    [RelayCommand]
    private async Task BrowseBatchFolderAsync()
    {
        if (_dialogManager == null)
            return;
        var folder = await _dialogManager.PromptFolderPathAsync(
            "Choose a folder for all videos",
            BatchFolder
        );
        if (!string.IsNullOrWhiteSpace(folder))
            BatchFolder = folder;
    }

    [RelayCommand]
    private void ShowNewFolder()
    {
        FolderError = null;
        IsCreatingFolder = true;
    }

    [RelayCommand]
    private void CancelNewFolder()
    {
        FolderError = null;
        IsCreatingFolder = false;
    }

    /// <summary>Creates "&lt;folder&gt;\&lt;name&gt;" (or reuses it if it already exists).</summary>
    [RelayCommand]
    private void CreateFolder()
    {
        var name = (NewFolderName ?? string.Empty).Trim().TrimEnd('.');
        if (name.Length == 0)
        {
            FolderError = "Type a folder name";
            return;
        }
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            FolderError = "A folder name can't contain \\ / : * ? \" < > |";
            return;
        }

        try
        {
            var path = Path.Combine(BatchFolder, name);
            Directory.CreateDirectory(path);
            FolderError = null;
            IsCreatingFolder = false;
            BatchFolder = path;
        }
        catch (Exception ex)
        {
            FolderError = $"Couldn't create the folder: {ex.Message}";
        }
    }

    // ---------------- Fit inside the window ----------------

    private double _availableHeight = 760;

    /// <summary>Main window height, set by the view so the card list never pushes the footer off.</summary>
    public double AvailableHeight
    {
        get => _availableHeight;
        set
        {
            _availableHeight = value;
            OnPropertyChanged(nameof(ListMaxHeight));
        }
    }

    /// <summary>Card list height: what's left after the header, options, notices and footer.</summary>
    public double ListMaxHeight
    {
        get
        {
            var chrome = 330.0;
            if (UseBatchFolder)
                chrome += 56;
            if (IsCreatingFolder)
                chrome += 44;
            if (ShowFlagged)
                chrome += 76;
            if (IsPromptVisible)
                chrome += 72;
            if (HasUnresolvedDuplicates)
                chrome += 34;
            return Math.Clamp(AvailableHeight - chrome, 180, 520);
        }
    }

    protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (
            e.PropertyName
            is nameof(UseBatchFolder)
                or nameof(IsCreatingFolder)
                or nameof(ShowFlagged)
                or nameof(IsPromptVisible)
                or nameof(HasUnresolvedDuplicates)
        )
            base.OnPropertyChanged(
                new System.ComponentModel.PropertyChangedEventArgs(nameof(ListMaxHeight))
            );
    }

    // ---------------- Footer ----------------

    /// <summary>The cards to download (loaded ones, in order) once the dialog closes with true.</summary>
    public IReadOnlyList<BulkVideoItemViewModel> ItemsToDownload =>
        Items.Where(i => i.IsLoaded).ToList();

    [RelayCommand(CanExecute = nameof(CanDownloadAll))]
    private void DownloadAll() => Close(true);

    [RelayCommand]
    private void Cancel() => Close(false);
}
