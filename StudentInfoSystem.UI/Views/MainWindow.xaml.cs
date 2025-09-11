using ControlzEx.Theming;
using Serilog;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views.Pages;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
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
    private UserAccount _currentUser;
    public MainWindow()
    {
        // ======================== 前置工作 ========================

        // ======================== 前置工作 ========================

        InitializeComponent();

        // ************************ 后置初始化 ************************

        // 可以在Bootstrapper中注入依赖
        _viewModel = new MainWindowViewModel();
        DataContext = _viewModel;

        // ************************ 后置初始化 ************************
        // 更新用户信息
        if (AppSettings.Instance.RememberedAccount != null)
        {
            AppTitleBar.UpdateUserInfo(AppSettings.Instance.RememberedAccount);
        }
        // 订阅登录请求事件
        //AppTitleBar.LoginRequested += AppTitleBar_LoginRequested;
    }
    // 窗体加载处理，变成真正的圆角矩形
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateWindowClip();
        // 订阅数据库路径更改事件
        AppTitleBar.DatabasePathChanged += (s, newPath) =>
        {
            // 这里实现数据库重新加载逻辑
            // 您可能需要通过视图模型或服务来重新初始化数据库连接
            MessageBox.Show($"数据库路径已更改为: {newPath}\n需要重启应用以使更改生效",
                           "数据库路径已更新", MessageBoxButton.OK, MessageBoxImage.Information);
        };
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
            Log.Information($"Menu: {menuTag}");
            _viewModel.ExecuteNavigation(menuTag);
        }
    }

    // 添加登录请求处理函数
    private void AppTitleBar_LoginRequested(object sender, RoutedEventArgs e)
    {
        ShowLoginWindow();
    }

    // 提取登录窗口显示逻辑为独立方法
    private void ShowLoginWindow()
    {
        var loginWindow = new LoginWindow();
        loginWindow.Owner = this;
        loginWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        loginWindow.LoginSuccess += (user) =>
        {
            // 登录成功后更新用户信息
            AppTitleBar.UpdateUserInfo(user);
            loginWindow.Close();
        };
        loginWindow.ShowDialog();
    }

    // 修改原有的UserAvatar_Click方法
    private void UserAvatar_Click(object sender, RoutedEventArgs e)
    {
        // 点击头像时显示登录界面或用户信息
        if (AppSettings.Instance.RememberedAccount == null)
        {
            ShowLoginWindow();
        }
        else
        {
            // 已登录，显示用户信息
            MessageBox.Show($"当前用户: {AppSettings.Instance.RememberedAccount.Username}\n" +
                           $"邮箱: {AppSettings.Instance.RememberedAccount.Email}",
                           "用户信息", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    // 实现INotifyPropertyChanged接口
    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

