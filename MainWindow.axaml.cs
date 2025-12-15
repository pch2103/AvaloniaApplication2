using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace AvaloniaApplication2;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void ShowMainContent()
    {
        MainContentControl.Content = new MainContentView();
    }

    public void ShowProxySettings()
    {
        MainContentControl.Content = new ProxySettingsView();
    }
    
    public void CloseWindow()
    {
        Close();
    }

    public void BeginWindowDrag(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }
}