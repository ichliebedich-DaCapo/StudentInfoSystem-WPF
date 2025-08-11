using ControlzEx.Theming;
using StudentInfoSystem.UI.Models;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.Utils;
using StudentInfoSystem.UI.ViewModels;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentInfoSystem.UI.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    private readonly MainWindowViewModel _viewModel;// 视图模型
    private readonly AppSettings _settings;// 应用设置
    public MainWindow()
    {
        // ======================== 前置工作 ========================
        // 从JSON加载设置
        _settings = JsonSettings.Load<AppSettings>();

        // 应用保存的主题
        ThemeService.ApplyTheme(_settings.IsDarkTheme);

        // ======================== 前置工作 ========================

        InitializeComponent();

        // ************************ 后置初始化 ************************

        // 应用保存的主题
        ThemeService.ApplyTheme(_settings.IsDarkTheme);

        // 监听设置变化
        _settings.PropertyChanged += SettingsChanged;

        // 可以在Bootstrapper中注入依赖
        _viewModel = new MainWindowViewModel();
        DataContext = _viewModel;

        AppTitleBar.ThemeToggled += OnThemeToggled;

        // 初始化主题图标
        AppTitleBar.SetThemeIcon(_settings.IsDarkTheme);
        // ************************ 后置初始化 ************************
    }

    // 窗口拖动方法
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        DragMove();
    }

    // 最小化
    private void MinimizeWindow(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    // 最大化/还原
    private void MaximizeWindow(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    // 关闭
    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        Close();
    }

    // 菜单项点击处理
    private void SideMenu_MenuItemClicked(object sender, RoutedEventArgs e)
    {
        if (sender is string menuTag)
        {
#if DEBUG
            Debug.WriteLine($"Menu: {menuTag}");
#endif
            _viewModel.ExecuteNavigation(menuTag);
        }
    }

    // 窗体加载处理，变成真正的圆角矩形
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateWindowClip();
    }
    private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateWindowClip();
    }
    private void UpdateWindowClip()
    {
        // 仅在非最大化状态下应用圆角裁剪
        if (WindowState != WindowState.Maximized)
        {
            // 创建圆角矩形几何图形
            var cornerRadius = (CornerRadius)Application.Current.Resources["WindowCornerRadius"];
            double radiusValue = cornerRadius.TopLeft;
            RectangleGeometry clipGeometry = new(
                new Rect(0, 0, ActualWidth, ActualHeight),
                radiusValue, // 圆角X半径
                radiusValue  // 圆角Y半径
            );
            Clip = clipGeometry;
        }
        else
        {
            // 最大化时移除裁剪恢复直角
            Clip = null;
        }
    }

    private readonly Debouncer _saveDebouncer = new(TimeSpan.FromSeconds(1));
    private void SettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        //if (e.PropertyName == nameof(AppSettings.IsDarkTheme))
        //{
        //    ThemeService.ApplyTheme(_settings.IsDarkTheme);
        //}

        //// 自动保存设置（实际应使用防抖）
        //JsonSettings.Save(_settings);

        // 使用防抖器避免频繁保存
        _saveDebouncer.Debounce(() =>
        {
            Dispatcher.InvokeAsync(() => JsonSettings.SaveAsync(_settings));
        });
    }

    private void OnThemeToggled(object sender, EventArgs e)
    {
        // 切换主题
        _settings.IsDarkTheme = !_settings.IsDarkTheme;

        // 应用新主题
        ThemeService.ApplyTheme(_settings.IsDarkTheme);

        // 更新主题图标
        AppTitleBar.SetThemeIcon(_settings.IsDarkTheme);
    }
}

// 防抖器实现
internal class Debouncer
{
    private readonly TimeSpan _delay;
    private CancellationTokenSource? _cts;

    public Debouncer(TimeSpan delay) => _delay = delay;

    public void Debounce(Action action)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        Task.Delay(_delay, _cts.Token)
            .ContinueWith(t =>
            {
                if (t.IsCompletedSuccessfully)
                    action();
            }, TaskScheduler.FromCurrentSynchronizationContext());
    }
}