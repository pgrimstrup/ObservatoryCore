using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace StarGazer.Main.Views;

public partial class PluginView : UserControl
{
    public event EventHandler FontSizeChanged;

    public double FontSize
    {
        get;
        set;
    }
    
    public PluginView()
    {
        InitializeComponent();
    }

    public void ResetColumnRowSizes()
    {
    }
}