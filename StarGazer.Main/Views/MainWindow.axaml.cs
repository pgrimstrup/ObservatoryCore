using System;
using System.Linq;
using System.Runtime;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StarGazer.Framework.Interfaces;
using StarGazer.Main.ViewModels;

namespace StarGazer.Main.Views;

public partial class MainWindow : Window
{
    public MainViewModel Model => (MainViewModel)this.DataContext!;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override async void OnLoaded(RoutedEventArgs e)
    {
        Model.Logger.LogInformation("MainWindow loaded");

        Model.Core.LoadCoreSettings();
        if (!Model.Core.Settings.MainWindowBounds.IsEmpty)
        {
            this.Position = new Avalonia.PixelPoint(
                Model.Core.Settings.MainWindowBounds.X,
                Model.Core.Settings.MainWindowBounds.Y);

            this.Width = Model.Core.Settings.MainWindowBounds.Width;
            this.Height = Model.Core.Settings.MainWindowBounds.Height;
        }

        var plugins = await Model.Core.InitializeAsync();
        foreach (var plugin in plugins.Where(p => p.PluginUI?.DataGrid != null))
        {
            var view = new PluginView();
            var viewModel = new PluginViewModel(plugin, view);

            // Font size changes on the grid
            view.FontSizeChanged += (s, e) => {
                Model.Core.Settings.GridFontSizes[plugin.GetType().FullName ?? ""] = view.FontSize;
            };

            // Speaking of which, initialize the font size
            if (Model.Core.Settings.GridFontSizes.TryGetValue(plugin.GetType().FullName ?? "", out var size))
            {
                view.FontSize = size;
                view.ResetColumnRowSizes();
            }

            Model.Plugins.Add(viewModel);
        }

    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        Model.Logger.LogInformation("Closing MainWindow");
        if (this.WindowState == WindowState.Normal)
        {
            var bounds = new WindowBounds((int)Position.X, (int)Position.Y, (int)Width, (int)Height, (int)WindowState);
            Model.Core.Settings.MainWindowBounds = bounds;
            Model.Core.SaveCoreSettings();
        }
    }

    private async void Settings_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Model.Logger.LogInformation("Show Settings Clicked");

        var view = new SettingsWindow();
        view.DataContext = new SettingsViewModel(Model.Core.Settings);

        if (await view.ShowDialog<bool>(this))
        {

        }
    }

    private void ReadCurrentLog_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Model.Logger.LogInformation("Read Current Log Clicked");
    }

    private void ReadEntireLog_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Model.Logger.LogInformation("Read Entire Log Clicked");
    }

    private void ResetLayout_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Model.Logger.LogInformation("Reset Layout Clicked");
    }

    private void ShowPluginsFolder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Model.Logger.LogInformation("Show Plugins Folder Clicked");
    }
}
