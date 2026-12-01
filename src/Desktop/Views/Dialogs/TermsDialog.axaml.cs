using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EnhancedYoutubeDownloader.Views.Dialogs;

public partial class TermsDialog : UserControl
{
    private TopLevel? _topLevel;

    public TermsDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // The update window with changed terms is taller than small app windows: cap the body so
    // it scrolls and the buttons stay on screen (learning 40: DialogHost doesn't scroll for us).
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // The update window can open right after the terms window closes; ignore clicks for a
        // moment so a quick second click on "Accept and continue" can't land on
        // "Decline and close" in the next window (seen in testing).
        IsHitTestVisible = false;
        Avalonia.Threading.DispatcherTimer.RunOnce(
            () => IsHitTestVisible = true,
            TimeSpan.FromMilliseconds(600)
        );

        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel != null)
            _topLevel.PropertyChanged += OnTopLevelPropertyChanged;
        LayoutUpdated += (_, _) => FitToWindow();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_topLevel != null)
            _topLevel.PropertyChanged -= OnTopLevelPropertyChanged;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnTopLevelPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TopLevel.ClientSizeProperty)
            FitToWindow();
    }

    private void FitToWindow()
    {
        if (_topLevel == null)
            return;
        var body = this.FindControl<ScrollViewer>("BodyScroll");
        var header = this.FindControl<Border>("HeaderPart");
        var footer = this.FindControl<Border>("FooterPart");
        if (body == null || header == null || footer == null)
            return;

        var available =
            _topLevel.ClientSize.Height - header.Bounds.Height - footer.Bounds.Height - 150; // dialog margins + app header/footer
        var max = Math.Max(160, available);
        if (Math.Abs(body.MaxHeight - max) > 1)
            body.MaxHeight = max;
    }
}
