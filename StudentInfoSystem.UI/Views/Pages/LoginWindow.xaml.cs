using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Views.Component;
using System.Windows;
using System.Windows.Input;

namespace StudentInfoSystem.UI.Views.Pages
{
    public partial class LoginWindow : Window
    {
        public event LoginSuccessEventHandler LoginSuccess;
        public delegate void LoginSuccessEventHandler(UserAccount user);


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
    }
}