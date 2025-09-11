using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Views.Component;
using System.Windows;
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
    }

    private void LoginComponent_LoginSuccess(object sender, UserAccount user)
    {
        LoginSuccess?.Invoke(user);
    }

    // 添加窗口拖动功能
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        DragMove();
    }

    // 关闭按钮点击事件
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
            Close();
        }
    }
}