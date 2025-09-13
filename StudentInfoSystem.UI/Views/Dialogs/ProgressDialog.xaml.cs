using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;

namespace StudentInfoSystem.UI.Views.Dialogs
{
    public partial class ProgressDialog : Window
    {
        private bool _isCompleted = false;
        private DispatcherTimer _autoCloseTimer;

        public string Message
        {
            get => MessageText.Text;
            set => MessageText.Text = value;
        }

        public bool CanCancel
        {
            get => CancelButton.Visibility == Visibility.Visible;
            set => CancelButton.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
        }

        public event EventHandler CancelRequested;

        public ProgressDialog()
        {
            InitializeComponent();
            Closing += OnClosing;
            Topmost = true; // 确保对话框在顶层
        }

        public new void Close()
        {
            // 确保在UI线程上执行关闭操作
            if (Dispatcher.CheckAccess())
            {
                base.Close();
            }
            else
            {
                Dispatcher.Invoke(() => base.Close());
            }
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            // 只有在未完成且不允许取消时阻止关闭
            if (!_isCompleted && !CanCancel)
            {
                e.Cancel = true;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
            Close();
        }

        // 静态方法用于创建和显示进度对话框
        public static ProgressDialog Show(string title, string message, bool canCancel = false, Window owner = null)
        {
            var dialog = new ProgressDialog
            {
                Title = title,
                Message = message,
                CanCancel = canCancel
            };

            if (owner != null)
            {
                dialog.Owner = owner;
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                // 设置主窗口不可交互
                owner.IsEnabled = false;
            }
            else
            {
                dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            dialog.Show();
            return dialog;
        }

        // 完成进度后关闭对话框
        public void Complete(string successMessage = "操作已完成")
        {
            Dispatcher.Invoke(() =>
            {
                _isCompleted = true;

                // 切换到完成状态
                ProgressBarControl.Style = null;
                ProgressBarControl.Value = 100;
                ProgressBarControl.IsIndeterminate = false;

                Message = successMessage;
                CancelButton.Visibility = Visibility.Collapsed;

                // 使用统一的定时器关闭方法
                StartAutoCloseTimer(1, successMessage); // 缩短为1秒
            });
        }

        // 报告错误并关闭对话框
        public void ReportError(string errorMessage)
        {
            Dispatcher.Invoke(() =>
            {
                _isCompleted = true;

                // 切换到错误状态
                ProgressBarControl.Style = null;
                ProgressBarControl.Foreground = System.Windows.Media.Brushes.Red;
                ProgressBarControl.Value = 100;

                Message = errorMessage;
                CancelButton.Visibility = Visibility.Collapsed;

                // 使用统一的定时器关闭方法
                StartAutoCloseTimer(3, errorMessage); // 缩短为3秒
            });
        }

        // 统一的定时器关闭方法
        private void StartAutoCloseTimer(int seconds, string message)
        {
            // 清理现有定时器
            if (_autoCloseTimer != null)
            {
                _autoCloseTimer.Stop();
                _autoCloseTimer = null;
            }

            _autoCloseTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(seconds)
            };

            _autoCloseTimer.Tick += (s, e) =>
            {
                _autoCloseTimer.Stop();
                _autoCloseTimer = null;

                // 恢复主窗口交互状态
                if (Owner != null)
                {
                    Owner.IsEnabled = true;
                    Owner.Activate(); // 确保主窗口获得焦点
                }

                Close();
            };

            _autoCloseTimer.Start();
        }

        // 确保窗口关闭时清理资源
        protected override void OnClosed(EventArgs e)
        {
            if (_autoCloseTimer != null)
            {
                _autoCloseTimer.Stop();
                _autoCloseTimer = null;
            }

            // 确保恢复主窗口状态
            if (Owner != null && !Owner.IsEnabled)
            {
                Owner.IsEnabled = true;
                Owner.Activate(); // 确保主窗口获得焦点
            }

            base.OnClosed(e);
        }
    }
}