using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using EnhancedYoutubeDownloader.ViewModels.Dialogs;

namespace EnhancedYoutubeDownloader.Views.Dialogs;

public partial class BulkDownloadDialog : UserControl
{
    private TopLevel? _topLevel;

    public BulkDownloadDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>Keep the dialog inside the window: tell the view model how tall the window is.</summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel != null)
        {
            _topLevel.SizeChanged += OnWindowSizeChanged;
            UpdateHeight();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_topLevel != null)
            _topLevel.SizeChanged -= OnWindowSizeChanged;
        _topLevel = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnWindowSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateHeight();

    private void UpdateHeight()
    {
        if (DataContext is BulkDownloadViewModel vm && _topLevel != null)
            vm.AvailableHeight = _topLevel.ClientSize.Height - 40; // DialogHost margin
    }
}
