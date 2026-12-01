using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using EnhancedYoutubeDownloader.ViewModels.Dialogs;

namespace EnhancedYoutubeDownloader.Views.Dialogs;

public partial class SettingsDialog : UserControl
{
    public SettingsDialog()
    {
        InitializeComponent();
        Loaded += (_, _) => ScrollToFocusSection();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Opened from a link (e.g. the duplicate-download dialog): scroll the section into view
    /// once the tab's content has been laid out.
    /// </summary>
    private void ScrollToFocusSection()
    {
        if (DataContext is not SettingsViewModel { FocusSection: { } section })
            return;

        DispatcherTimer.RunOnce(
            () => this.FindControl<Control>(section)?.BringIntoView(),
            TimeSpan.FromMilliseconds(150)
        );
    }
}
