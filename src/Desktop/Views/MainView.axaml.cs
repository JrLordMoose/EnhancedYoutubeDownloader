using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using EnhancedYoutubeDownloader.Controls;
using EnhancedYoutubeDownloader.Services;
using EnhancedYoutubeDownloader.ViewModels;

namespace EnhancedYoutubeDownloader.Views;

public partial class MainView : Window
{
    public MainView()
    {
        InitializeComponent();

        // The link box is one line: a pasted multi-line list would keep only its first line.
        // Turn line breaks into ", " so a pasted list of links becomes a bulk batch.
        if (this.FindControl<TextBox>("QueryTextBox") is { } queryBox)
            queryBox.PastingFromClipboard += OnQueryPasting;

        // Call InitializeAsync when the window is opened
        this.Opened += async (sender, args) =>
        {
            if (DataContext is MainViewModel viewModel)
            {
                viewModel.Celebrations.Player = PlayCelebrationAsync;
                await viewModel.InitializeCommand.ExecuteAsync(null);
            }
        };
    }

    private CancellationTokenSource? _celebrationSkip;

    /// <summary>
    /// Shows one celebration over everything (dialogs included) and waits until it ends, the
    /// user clicks or presses a key, or a safety timeout passes. Reduced motion shows the
    /// final frame briefly instead.
    /// </summary>
    private async Task PlayCelebrationAsync(string html)
    {
        if (
            this.FindControl<Border>("CelebrationLayer") is not { } layer
            || this.FindControl<Border>("CelebrationFrame") is not { } frame
            || layer.IsVisible
        )
            return;

        var dark = ActualThemeVariant == ThemeVariant.Dark;
        var animation = SvgAnimation.Load(html, dark);
        var reduced = CelebrationService.PrefersReducedMotion();

        using var skip = new CancellationTokenSource();
        _celebrationSkip = skip;
        frame.Child = animation.Root;
        layer.IsVisible = true;
        layer.PointerPressed += OnCelebrationSkip;
        layer.KeyDown += OnCelebrationSkip;
        layer.Focus();
        try
        {
            if (!reduced)
                _ = animation.PlayAsync(skip.Token);
            var hold = reduced
                ? TimeSpan.FromSeconds(1.6)
                : animation.Length + TimeSpan.FromSeconds(0.6);
            if (hold > TimeSpan.FromSeconds(5))
                hold = TimeSpan.FromSeconds(5);
            if (DataContext is MainViewModel { Celebrations.HoldUntilDismissed: true })
                hold = TimeSpan.FromSeconds(30);
            await Task.Delay(hold, skip.Token);
        }
        catch (OperationCanceledException)
        {
            // skipped
        }
        finally
        {
            layer.PointerPressed -= OnCelebrationSkip;
            layer.KeyDown -= OnCelebrationSkip;
            layer.IsVisible = false;
            frame.Child = null;
            _celebrationSkip = null;
        }
    }

    private void OnCelebrationSkip(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        _celebrationSkip?.Cancel();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void OnQueryPasting(object? sender, RoutedEventArgs e)
    {
        if (sender is not TextBox box || Clipboard is not { } clipboard)
            return;

        // Must be marked handled before awaiting, or the TextBox pastes its first line itself
        e.Handled = true;
        var text = await clipboard.GetTextAsync();
        if (string.IsNullOrEmpty(text))
            return;

        var lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
        var joined = string.Join(", ", Array.ConvertAll(lines, l => l.Trim().TrimEnd(',')));
        box.SelectedText = joined; // replaces any selection, or inserts at the caret
    }

    private void OnQueryTextBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is MainViewModel viewModel)
        {
            // Check if the command can execute
            if (viewModel.Dashboard.ProcessQueryCommand.CanExecute(null))
            {
                // Execute the command
                viewModel.Dashboard.ProcessQueryCommand.Execute(null);
                e.Handled = true;
            }
        }
    }
}
