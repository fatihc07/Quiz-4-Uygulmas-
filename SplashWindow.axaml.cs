using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace KutuphaneApp;

public partial class SplashWindow : Window
{
    public SplashWindow()
    {
        InitializeComponent();
        Opened += SplashWindow_Opened;
    }

    private async void SplashWindow_Opened(object? sender, EventArgs e)
    {
        await Task.Delay(3000);

        var mainWindow = new MainWindow();
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = mainWindow;
        }
        mainWindow.Show();
        Close();
    }
}
