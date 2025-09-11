using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Utils;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudentInfoSystem.UI.Views.Pages;

public partial class LoginWindow : Window
{
    public event LoginSuccessEventHandler LoginSuccess;
    public delegate void LoginSuccessEventHandler(UserAccount user);
    // 添加字段记录当前登录的用户
    private UserAccount _currentUser;
    // 添加属性标识是否在启动过程中
    public bool IsDuringStartup { get; set; } = true;

    // 保存登录信息的临时变量
    private string _lastUsername = "";
    private string _lastPassword = "";

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += LoginWindow_Loaded;
    }

    private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // 检查是否有记住的账号
        if (AppSettings.Instance.RememberedAccount != null)
        {
            // 显示用户信息面板
            ShowUserInfo(AppSettings.Instance.RememberedAccount);
        }
        else
        {
            // 恢复上次的登录信息
            UsernameTextBox.Text = AppSettings.Instance.LastUsername;
            PasswordBox.Password = AppSettings.Instance.LastPassword;

            // 显示登录表单
            UserInfoPanel.Visibility = Visibility.Collapsed;
            LoginCard.Visibility = Visibility.Visible;
        }

        // 设置焦点到用户名输入框
        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (LoginCard.Visibility == Visibility.Visible)
            {
                UsernameTextBox?.Focus();
            }
        }), System.Windows.Threading.DispatcherPriority.Background);
    }
    public void ShowUserInfo(UserAccount user)
    {
        _currentUser = user;

        if (user != null)
        {
            // 隐藏登录表单，显示用户信息
            LoginCard.Visibility = Visibility.Collapsed;
            UserInfoPanel.Visibility = Visibility.Visible;

            // 设置用户信息
            UserNameText.Text = user.Username;
            UserEmailText.Text = user.Email;

            // 保存最后一次登录信息
            AppSettings.Instance.LastUsername = user.Username;
            AppSettings.Instance.LastPassword = SecurityHelper.SimpleDecrypt(user.PasswordHash);
        }
        else
        {
            // 显示登录表单，隐藏用户信息
            UserInfoPanel.Visibility = Visibility.Collapsed;
            LoginCard.Visibility = Visibility.Visible;
        }
    }

    // 添加返回按钮事件处理
    private void ReturnButton_Click(object sender, RoutedEventArgs e)
    {
        // 显示用户信息面板，隐藏登录表单
        UserInfoPanel.Visibility = Visibility.Visible;
        LoginCard.Visibility = Visibility.Collapsed;
    }


    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        // 保存当前的登录信息
        AppSettings.Instance.LastUsername = UsernameTextBox.Text;
        AppSettings.Instance.LastPassword = PasswordBox.Password;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string username = UsernameTextBox.Text.Trim();
        string password = PasswordBox.Password;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowError("用户名和密码不能为空");
            return;
        }

        // 查找用户
        var user = AppSettings.Instance.UserAccounts.FirstOrDefault(u => u.Username == username);
        if (user == null)
        {
            ShowError("用户名不存在");
            return;
        }

        // 验证密码
        // 注意：实际应用中应该使用更安全的密码验证方式
        string decryptedPassword = SecurityHelper.SimpleDecrypt(user.PasswordHash);
        if (password != decryptedPassword)
        {
            ShowError("密码不正确");
            return;
        }

        // 记住密码设置
        if (RememberMeCheckBox.IsChecked == true)
        {
            AppSettings.Instance.RememberedAccount = user;
        }
        else
        {
            AppSettings.Instance.RememberedAccount = null;
        }

        // 登录成功后显示用户信息
        ShowUserInfo(user);

        // 触发登录成功事件
        LoginSuccess?.Invoke(user);
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        string username = RegUsernameTextBox.Text.Trim();
        string email = EmailTextBox.Text.Trim();
        string password = RegPasswordBox.Password;
        string confirmPassword = ConfirmPasswordBox.Password;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            ShowError("所有字段都必须填写");
            return;
        }

        if (password != confirmPassword)
        {
            ShowError("两次输入的密码不一致");
            return;
        }

        if (AppSettings.Instance.UserAccounts.Any(u => u.Username == username))
        {
            ShowError("用户名已存在");
            return;
        }

        if (AppSettings.Instance.UserAccounts.Any(u => u.Email == email))
        {
            ShowError("邮箱已被注册");
            return;
        }

        // 创建新用户
        var newUser = new UserAccount
        {
            Username = username,
            Email = email,
            PasswordHash = SecurityHelper.SimpleEncrypt(password) // 加密存储
        };

        AppSettings.Instance.UserAccounts.Add(newUser);

        // 注册成功后切换到登录表单，而不是自动登录
        SwitchToLoginForm();

        // 清空注册表单
        RegUsernameTextBox.Text = "";
        EmailTextBox.Text = "";
        RegPasswordBox.Password = "";
        ConfirmPasswordBox.Password = "";

        // 显示注册成功消息
        ShowError("注册成功，请登录");
    }
    // 添加账户选择功能
    public void ShowAccountSelection()
    {
        // 创建账户选择对话框
        var accountDialog = new Window
        {
            Title = "选择账户",
            Width = 300,
            Height = 400,
            WindowStartupLocation = WindowStartupLocation.CenterScreen, // 先设置为屏幕居中
            SizeToContent = SizeToContent.Manual
        };

        // 只有在当前窗口已经显示的情况下才设置Owner
        if (this.IsVisible)
        {
            accountDialog.Owner = this;
            accountDialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }

        var stackPanel = new StackPanel();

        // 添加账户列表
        var listBox = new ListBox
        {
            Margin = new Thickness(10),
            ItemsSource = AppSettings.Instance.UserAccounts
        };

        listBox.DisplayMemberPath = "Username";
        stackPanel.Children.Add(listBox);

        // 添加按钮
        var buttonPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(10)
        };

        var selectButton = new Button
        {
            Content = "选择",
            Margin = new Thickness(5),
            Width = 80
        };

        selectButton.Click += (s, e) =>
        {
            if (listBox.SelectedItem is UserAccount selectedAccount)
            {
                // 自动填充登录信息
                UsernameTextBox.Text = selectedAccount.Username;
                PasswordBox.Password = SecurityHelper.SimpleDecrypt(selectedAccount.PasswordHash);
                accountDialog.DialogResult = true;
            }
        };

        var removeButton = new Button
        {
            Content = "移除",
            Margin = new Thickness(5),
            Width = 80
        };

        removeButton.Click += (s, e) =>
        {
            if (listBox.SelectedItem is UserAccount selectedAccount)
            {
                AppSettings.Instance.UserAccounts.Remove(selectedAccount);
                listBox.ItemsSource = null;
                listBox.ItemsSource = AppSettings.Instance.UserAccounts;
            }
        };

        var cancelButton = new Button
        {
            Content = "取消",
            Margin = new Thickness(5),
            Width = 80
        };

        cancelButton.Click += (s, e) =>
        {
            accountDialog.DialogResult = false;
        };

        buttonPanel.Children.Add(selectButton);
        buttonPanel.Children.Add(removeButton);
        buttonPanel.Children.Add(cancelButton);
        stackPanel.Children.Add(buttonPanel);

        accountDialog.Content = stackPanel;

        if (accountDialog.ShowDialog() == true)
        {
            // 用户选择了一个账户
            SwitchToLoginForm();
        }
    }
    private void SwitchToRegisterButton_Click(object sender, RoutedEventArgs e)
    {
        SwitchToRegisterForm();
    }

    private void SwitchToLoginButton_Click(object sender, RoutedEventArgs e)
    {
        SwitchToLoginForm();

        // 如果是从用户信息面板切换回来，显示用户信息面板
        if (_currentUser != null)
        {
            UserInfoPanel.Visibility = Visibility.Visible;
            LoginCard.Visibility = Visibility.Collapsed;
        }
    }


    private void SwitchToRegisterForm()
    {
        LoginForm.Visibility = Visibility.Collapsed;
        RegisterForm.Visibility = Visibility.Visible;
        RegisterScrollViewer.Visibility = Visibility.Visible;
        TitleText.Text = "注册";
        ClearForm();

        // 设置焦点到用户名输入框
        Dispatcher.BeginInvoke(new Action(() =>
        {
            RegUsernameTextBox.Focus();
        }), System.Windows.Threading.DispatcherPriority.Render);

        // 重置滚动位置
        RegisterScrollViewer.ScrollToVerticalOffset(0);
    }

    private void SwitchToLoginForm()
    {
        LoginForm.Visibility = Visibility.Visible;
        RegisterForm.Visibility = Visibility.Collapsed;
        RegisterScrollViewer.Visibility = Visibility.Collapsed;
        TitleText.Text = "登录";
        ClearForm();

        // 设置焦点到用户名输入框
        Dispatcher.BeginInvoke(new Action(() =>
        {
            UsernameTextBox.Focus();
        }), System.Windows.Threading.DispatcherPriority.Render);
    }

    private void ClearForm()
    {
        ErrorContainer.Visibility = Visibility.Collapsed;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorContainer.Visibility = Visibility.Visible;
    }

    // 添加窗口拖动功能
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        DragMove();
    }

    // 关闭按钮点击事件 - 修复逻辑
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsDuringStartup)
        {
            // 启动过程中关闭登录窗口则退出整个应用
            Application.Current.Shutdown();
        }
        else
        {
            // 正常使用过程中只关闭登录窗口
            this.DialogResult = false;
            Close();
        }
    }

    // 添加ESC键关闭支持
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            if (IsDuringStartup)
            {
                Application.Current.Shutdown();
            }
            else
            {
                Close();
            }
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }
}