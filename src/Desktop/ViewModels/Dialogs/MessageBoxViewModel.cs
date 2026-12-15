using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Framework;

namespace EnhancedYoutubeDownloader.ViewModels.Dialogs;

public partial class MessageBoxViewModel : DialogViewModelBase
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _message = string.Empty;

    [ObservableProperty]
    private string _primaryButtonText = "OK";

    [ObservableProperty]
    private string _secondaryButtonText = string.Empty;

    /// <summary>Optional help link shown under the message (hidden when empty).</summary>
    [ObservableProperty]
    private string _helpLinkUrl = string.Empty;

    [ObservableProperty]
    private string _helpLinkText = "Learn more";

    /// <summary>Shows a warning triangle instead of the info icon.</summary>
    [ObservableProperty]
    private bool _isWarning;

    /// <summary>
    /// For irreversible actions: the primary button turns red and Enter no longer triggers it
    /// (only an explicit click does). Esc still cancels.
    /// </summary>
    [ObservableProperty]
    private bool _isDestructive;

    /// <summary>
    /// Optional third button (hidden when empty) that runs <see cref="ExtraButtonAction"/>
    /// and keeps the dialog open, e.g. "Copy Title" next to "Copy Link".
    /// </summary>
    [ObservableProperty]
    private string _extraButtonText = string.Empty;

    /// <summary>
    /// Puts the secondary (Close) button last, after the primary one: "Copy Title, Copy Link,
    /// Close". Other dialogs keep the usual "Cancel, OK" order.
    /// </summary>
    [ObservableProperty]
    private bool _isSecondaryButtonLast;

    /// <summary>Runs on the extra button; returns the text to show briefly as feedback.</summary>
    public Func<Task<string?>>? ExtraButtonAction { get; init; }

    public MessageBoxViewModel() { }

    [RelayCommand]
    private async Task ClickExtraAsync()
    {
        if (ExtraButtonAction is null)
            return;

        var original = ExtraButtonText;
        var feedback = await ExtraButtonAction();
        if (string.IsNullOrEmpty(feedback))
            return;

        ExtraButtonText = feedback;
        await Task.Delay(1500);
        ExtraButtonText = original;
    }

    [RelayCommand]
    private void OpenHelpLink()
    {
        if (string.IsNullOrWhiteSpace(HelpLinkUrl))
            return;

        try
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(HelpLinkUrl) { UseShellExecute = true }
            );
        }
        catch (Exception)
        {
            // No default browser: nothing else to do
        }
    }

    [RelayCommand]
    private void ClickPrimary()
    {
        Close(true);
    }

    [RelayCommand]
    private void ClickSecondary()
    {
        Close(false);
    }
}
