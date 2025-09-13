using System;
using System.ComponentModel;
using System.Windows;

namespace StudentInfoSystem.UI.Views.Dialogs
{
    public partial class ProgressDialog : Window
    {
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
        }
        public void Close()
        {
            Dispatcher.Invoke(() =>
            {
                if (IsLoaded)
                    base.Close();
            });
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            // 防止用户点击关闭按钮关闭对话框
            if (!CanCancel)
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
                // 切换到完成状态
                ProgressBarControl.Style = null;
                ProgressBarControl.Value = 100;
                ProgressBarControl.IsIndeterminate = false;

                Message = successMessage;
                CancelButton.Visibility = Visibility.Collapsed;

                // 2秒后自动关闭
                var timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(2)
                };

                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    Close();
                };

                timer.Start();
            });
        }

        // 报告错误并关闭对话框
        public void ReportError(string errorMessage)
        {
            Dispatcher.Invoke(() =>
            {
                // 切换到错误状态
                ProgressBarControl.Style = null;
                ProgressBarControl.Foreground = System.Windows.Media.Brushes.Red;
                ProgressBarControl.Value = 100;

                Message = errorMessage;
                CancelButton.Visibility = Visibility.Collapsed;

                // 5秒后自动关闭
                var timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(5)
                };

                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    Close();
                };

                timer.Start();
            });
        }
    }
}