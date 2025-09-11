using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Views.Component;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudentInfoSystem.UI.Views.Pages;

public partial class LoginWindow : Window
{
    public event LoginSuccessEventHandler LoginSuccess;
    public delegate void LoginSuccessEventHandler(UserAccount user);

    // 添加属性标识是否在启动过程中
    public bool IsDuringStartup { get; set; } = true;

    public LoginWindow()
    {
        InitializeComponent();
        LoginComponent.LoginSuccess += LoginComponent_LoginSuccess;

        // 添加加载事件处理
        Loaded += LoginWindow_Loaded;
    }

    private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // 窗口加载后设置焦点到用户名输入框
        var loginComponent = this.FindName("LoginComponent") as LoginComponent;
        if (loginComponent != null)
        {
            // 使用Dispatcher延迟设置焦点，确保组件已完全加载
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var usernameTextBox = loginComponent.FindName("UsernameTextBox") as TextBox;
                usernameTextBox?.Focus();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }
    }

    private void LoginComponent_LoginSuccess(object sender, UserAccount user)
    {
        LoginSuccess?.Invoke(user);

        // 登录成功后立即关闭窗口
        this.DialogResult = true;
        Close();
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