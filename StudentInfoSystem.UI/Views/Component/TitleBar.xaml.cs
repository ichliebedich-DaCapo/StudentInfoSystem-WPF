using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.Views;
using StudentInfoSystem.UI.Views.Pages;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Effects;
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
        // 检查是否已登录
        if (AppSettings.Instance.RememberedAccount != null)
        {
            // 已登录，显示用户信息卡片
            ShowUserInfoCard();
        }
        else
        {
            // 未登录，显示登录窗口
            ShowLoginDialog();
        }
    }
    // 显示用户信息卡片
    private void ShowUserInfoCard() { 

    }
    private Popup _userInfoPopup;

    // 关闭用户信息卡片
    private void CloseUserInfoCard()
    {
        if (_userInfoPopup != null)
        {
            _userInfoPopup.IsOpen = false;
            _userInfoPopup = null;
        }
    }

    // 显示用户信息对话框
    private void ShowUserInfoDialog()
    {
        var userInfoDialog = new Window
        {
            Title = "用户信息",
            Width = 300,
            Height = 250,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Owner = Application.Current.MainWindow
        };

        var stackPanel = new StackPanel { Margin = new Thickness(20) };

        // 用户头像
        var icon = new PackIcon
        {
            Kind = PackIconKind.AccountCircle,
            Width = 64,
            Height = 64,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Brushes.SteelBlue
        };
        stackPanel.Children.Add(icon);

        // 用户名
        var usernameText = new TextBlock
        {
            Text = AppSettings.Instance.RememberedAccount.Username,
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 10, 0, 5)
        };
        stackPanel.Children.Add(usernameText);

        // 邮箱
        var emailText = new TextBlock
        {
            Text = AppSettings.Instance.RememberedAccount.Email,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Brushes.Gray
        };
        stackPanel.Children.Add(emailText);

        // 按钮面板
        var buttonPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 20, 0, 0)
        };

        // 切换账户按钮
        var switchAccountButton = new Button
        {
            Content = "切换账户",
            Width = 100,
            Margin = new Thickness(5)
        };
        switchAccountButton.Click += (s, e) =>
        {
            userInfoDialog.DialogResult = true;
        };

        // 注销按钮
        var logoutButton = new Button
        {
            Content = "注销",
            Width = 100,
            Margin = new Thickness(5),
            Foreground = Brushes.Red
        };
        logoutButton.Click += (s, e) =>
        {
            AppSettings.Instance.RememberedAccount = null;
            userInfoDialog.DialogResult = false;
        };

        buttonPanel.Children.Add(switchAccountButton);
        buttonPanel.Children.Add(logoutButton);
        stackPanel.Children.Add(buttonPanel);

        userInfoDialog.Content = stackPanel;

        if (userInfoDialog.ShowDialog() == true)
        {
            // 用户选择切换账户，显示登录窗口
            ShowLoginDialog();
        }
        else if (AppSettings.Instance.RememberedAccount == null)
        {
            // 用户已注销，更新UI
            UpdateUserInfo(null);
        }
    }

    // 显示登录对话框
    private void ShowLoginDialog()
    {
        var loginWindow = new LoginWindow
        {
            IsDuringStartup = false,
            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        loginWindow.LoginSuccess += (user) =>
        {
            // 登录成功后更新用户信息
            UpdateUserInfo(user);
        };

        // 显示账户选择而不是直接显示登录窗口
        if (AppSettings.Instance.UserAccounts.Count > 0)
        {
            loginWindow.ShowAccountSelection();
        }
        else
        {
            loginWindow.ShowDialog();
        }
    }

    // 添加菜单事件处理
    private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void MenuItem_GenerateData_Click(object sender, RoutedEventArgs e)
    {
        var generateWindow = new GenerateDataWindow
        {
            Owner = Application.Current.MainWindow
        };

        if (generateWindow.ShowDialog() == true && !string.IsNullOrEmpty(generateWindow.DatabasePath))
        {
            // 更新数据库路径设置
            AppSettings.Instance.SavedDataBasePath = generateWindow.DatabasePath;

            // 触发数据库重新加载事件
            DatabasePathChanged?.Invoke(this, generateWindow.DatabasePath);
        }
    }

    private void MenuItem_NewDatabase_Click(object sender, RoutedEventArgs e)
    {
        // 实现新建数据库功能
        SaveFileDialog saveFileDialog = new SaveFileDialog
        {
            Filter = "SQLite 数据库文件 (*.db)|*.db",
            FileName = "NewDatabase.db"
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            // 创建新数据库文件
            File.Create(saveFileDialog.FileName).Close();

            // 更新设置
            AppSettings.Instance.SavedDataBasePath = saveFileDialog.FileName;

            // 触发数据库重新加载事件
            DatabasePathChanged?.Invoke(this, saveFileDialog.FileName);
        }
    }

    private void MenuItem_OpenDatabase_Click(object sender, RoutedEventArgs e)
    {
        // 实现打开数据库功能
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Filter = "SQLite 数据库文件 (*.db)|*.db",
            CheckFileExists = true
        };

        if (openFileDialog.ShowDialog() == true)
        {
            // 更新设置
            AppSettings.Instance.SavedDataBasePath = openFileDialog.FileName;

            // 触发数据库重新加载事件
            DatabasePathChanged?.Invoke(this, openFileDialog.FileName);
        }
    }

    // 添加数据库路径更改事件
    public event RoutedEventHandler<string> DatabasePathChanged;

    // 用于传递字符串参数的事件处理器
    public delegate void RoutedEventHandler<T>(object sender, T e);

    // 在TitleBar类中添加
    public void UpdateUserInfo(UserAccount user)
    {
        // 更新头像按钮显示
        if (user != null)
        {
            // 可以在这里设置用户头像或用户名显示
            AvatarButton.ToolTip = $"当前用户: {user.Username}";

            // 如果有邮箱，也可以显示
            if (!string.IsNullOrEmpty(user.Email))
            {
                AvatarButton.ToolTip += $"\n{user.Email}";
            }
        }
    }
}