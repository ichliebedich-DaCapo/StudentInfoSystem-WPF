using System.Windows;
using MaterialDesignThemes.Wpf;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Views.Component
{
    public partial class NotificationWindow : Window
    {
        public PackIconKind IconKind { get; }
        public Brush IconColor { get; }
        public string Title { get; }
        public string Message { get; }

        public NotificationWindow(string title, string message, string icon = "Information")
        {
            InitializeComponent();

            // 设置通知内容
            Title = title;
            Message = message;

            // 根据类型设置图标
            switch (icon.ToLower())
            {
                case "error":
                    IconKind = PackIconKind.AlertCircle;
                    IconColor = Brushes.Red;
                    break;
                case "warning":
                    IconKind = PackIconKind.Alert;
                    IconColor = Brushes.Orange;
                    break;
                case "success":
                    IconKind = PackIconKind.CheckCircle;
                    IconColor = Brushes.Green;
                    break;
                default:
                    IconKind = PackIconKind.Information;
                    IconColor = Brushes.DodgerBlue;
                    break;
            }

            DataContext = this;
            SetPosition();
        }

        private void SetPosition()
        {
            // 显示在屏幕右下角
            var desktopWorkingArea = SystemParameters.WorkArea;
            Left = desktopWorkingArea.Right - Width - 20;
            Top = desktopWorkingArea.Bottom - Height - 20;
        }
    }
}