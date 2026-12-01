using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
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
                await viewModel.InitializeCommand.ExecuteAsync(null);
            }
        };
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
