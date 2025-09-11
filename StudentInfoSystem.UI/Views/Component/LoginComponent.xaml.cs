using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Utils;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace StudentInfoSystem.UI.Views.Component
{
    public partial class LoginComponent : UserControl
    {
        public LoginComponent()
        {
            InitializeComponent();
            Loaded += LoginComponent_Loaded;
        }

        private void LoginComponent_Loaded(object sender, RoutedEventArgs e)
        {
            // 检查是否有记住的账号
            if (AppSettings.Instance.RememberedAccount != null)
            {
                UsernameTextBox.Text = AppSettings.Instance.RememberedAccount.Username;
                RememberMeCheckBox.IsChecked = true;

                // 自动填充密码（实际密码已加密存储）
                var rememberedUser = AppSettings.Instance.RememberedAccount;
                string decryptedPassword = SecurityHelper.SimpleDecrypt(rememberedUser.PasswordHash);
                PasswordBox.Password = decryptedPassword;
            }

            // 如果是首次运行，显示注册表单
            if (AppSettings.Instance.IsFirstRun && !AppSettings.Instance.UserAccounts.Any())
            {
                SwitchToRegisterForm();
                AppSettings.Instance.IsFirstRun = false;
            }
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

            // 登录成功，触发事件
            LoginSuccess?.Invoke(this, user);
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

            // 自动登录
            LoginSuccess?.Invoke(this, newUser);
        }

        private void SwitchToRegisterButton_Click(object sender, RoutedEventArgs e)
        {
            SwitchToRegisterForm();
        }

        private void SwitchToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            SwitchToLoginForm();
        }

        private void SwitchToRegisterForm()
        {
            LoginForm.Visibility = Visibility.Collapsed;
            RegisterForm.Visibility = Visibility.Visible;
            TitleText.Text = "注册";
            ClearForm();
        }

        private void SwitchToLoginForm()
        {
            RegisterForm.Visibility = Visibility.Collapsed;
            LoginForm.Visibility = Visibility.Visible;
            TitleText.Text = "登录";
            ClearForm();
        }

        private void ClearForm()
        {
            UsernameTextBox.Text = "";
            PasswordBox.Password = "";
            RegUsernameTextBox.Text = "";
            EmailTextBox.Text = "";
            RegPasswordBox.Password = "";
            ConfirmPasswordBox.Password = "";
            ErrorText.Visibility = Visibility.Collapsed;
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        // 登录成功事件
        public event LoginSuccessEventHandler LoginSuccess;
        public delegate void LoginSuccessEventHandler(object sender, UserAccount user);
    }
}