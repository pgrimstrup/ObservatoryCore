using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using StarGazer.Main.ViewModels;

namespace StarGazer.Main.Views;

public partial class SettingsWindow : Window
{
    public SettingsViewModel Model => (SettingsViewModel)DataContext!;

    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void OkClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(true);
    }

    private void CancelClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false);
    }

    private void OnTestClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void BrowseJournalFolder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}