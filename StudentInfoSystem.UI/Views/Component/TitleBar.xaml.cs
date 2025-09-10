using MaterialDesignThemes.Wpf;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace StudentInfoSystem.UI.Views.Component;

public partial class TitleBar : UserControl
{
    private DispatcherTimer _clockTimer; // 添加计时器字段
    public TitleBar()
    { 
        InitializeComponent();
        SetThemeIcon(AppSettings.Instance.IsDarkTheme);
        _clockTimer = InitializeClock();
    }

    // 窗口控制事件
    public event RoutedEventHandler? MinimizeClicked;
    public event RoutedEventHandler? MaximizeClicked;
    public event RoutedEventHandler? CloseClicked;


    private void Minimize_Click(object sender, RoutedEventArgs e) =>
        MinimizeClicked?.Invoke(this, e);

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        MaximizeClicked?.Invoke(this, e);

    private void Close_Click(object sender, RoutedEventArgs e) =>
        CloseClicked?.Invoke(this, e);

    // 更新时间显示
    private void UpdateTimeDisplay()
    {
        TimeDisplay.Text = DateTime.Now.ToString("yyyy年MM月dd日 HH:mm");
    }

    private DispatcherTimer InitializeClock()
    {
        // 初始化时钟
        UpdateTimeDisplay();

        // 设置每分钟更新一次的计时器
        _clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMinutes(1)
        };
        _clockTimer.Tick += (s, e) => UpdateTimeDisplay();
        _clockTimer.Start();
        return _clockTimer;
    }

    // 切换主题
    private void ThemeToggle_Click(object sender, RoutedEventArgs e)
    {
        var newTheme = !AppSettings.Instance.IsDarkTheme;
        AppSettings.Instance.IsDarkTheme = newTheme;
        SetThemeIcon(newTheme);
    }
    // 更新方法，用于设置正确的图标
    public void SetThemeIcon(bool isDarkTheme)
    {
        // 异步切换避免UI阻塞
        Application.Current.Dispatcher.InvokeAsync(() =>
        {
            ThemeService.ApplyTheme(isDarkTheme);
        });
        ThemeIcon.Kind = isDarkTheme ? PackIconKind.WeatherSunny : PackIconKind.WeatherNight;
    }

    public event RoutedEventHandler? UserAvatarClicked;

    // 头像点击事件处理
    private void AvatarButton_Click(object sender, RoutedEventArgs e)
    {
        UserAvatarClicked?.Invoke(this, e);
    }
}