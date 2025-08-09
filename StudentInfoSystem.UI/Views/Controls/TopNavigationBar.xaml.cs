using System.Windows;
using System.Windows.Controls;
using System;

namespace StudentInfoSystem.UI.Views.Controls;

public partial class TopNavigationBar : UserControl
{
    public TopNavigationBar()
    {
        InitializeComponent();
        Loaded += (s, e) => UpdateTime();
        SetupTimer();
    }

    private void SetupTimer()
    {
        var timer = new System.Windows.Threading.DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (s, e) => UpdateTime();
        timer.Start();
    }

    private void UpdateTime()
    {
        TimeText.Text = DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss");
    }

    private void MinimizeWindow(object sender, RoutedEventArgs e)
    {
        Window.GetWindow(this).WindowState = WindowState.Minimized;
    }

    private void MaximizeWindow(object sender, RoutedEventArgs e)
    {
        var window = Window.GetWindow(this);
        window.WindowState = window.WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        Window.GetWindow(this).Close();
    }
}