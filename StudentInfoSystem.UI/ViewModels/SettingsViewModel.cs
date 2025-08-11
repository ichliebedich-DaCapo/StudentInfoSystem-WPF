using MaterialDesignThemes.Wpf;
using StudentInfoSystem.UI.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace StudentInfoSystem.UI.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        // 主题颜色集合
        public SolidColorBrush[] ThemeColors { get; } =
        {
            new SolidColorBrush(Color.FromRgb(187, 134, 252)), // 紫色
            new SolidColorBrush(Color.FromRgb(3, 218, 198)),   // 青色
            new SolidColorBrush(Color.FromRgb(207, 102, 121)), // 粉色
            new SolidColorBrush(Color.FromRgb(1, 135, 134)),   // 深青
            new SolidColorBrush(Color.FromRgb(255, 152, 0))    // 橙色
        };


        private string _language = "中文";
        public string Language
        {
            get => _language;
            set => SetField(ref _language, value);
        }

        private bool _autoSaveEnabled = true;
        public bool AutoSaveEnabled
        {
            get => _autoSaveEnabled;
            set => SetField(ref _autoSaveEnabled, value);
        }

        private int _saveInterval = 15;
        public int SaveInterval
        {
            get => _saveInterval;
            set => SetField(ref _saveInterval, value);
        }

        // 命令
        public ICommand ResetSettingsCommand { get; }
        public ICommand ExportDataCommand { get; }
        public ICommand ImportDataCommand { get; }

        public SettingsViewModel()
        {
            // 初始化默认主题颜色


            // 初始化命令
            ResetSettingsCommand = new RelayCommand(ResetSettings);
            ExportDataCommand = new RelayCommand(ExportData);
            ImportDataCommand = new RelayCommand(ImportData);
        }


        private void ResetSettings()
        {
            // 重置到默认设置
            Language = "中文";
            AutoSaveEnabled = true;
            SaveInterval = 15;

            MessageBox.Show("设置已重置为默认值", "重置成功",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportData()
        {
            // TODO: 实现数据导出逻辑
            MessageBox.Show("数据导出功能即将在下一版本实现", "功能开发中",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ImportData()
        {
            // TODO: 实现数据导入逻辑
            MessageBox.Show("数据导入功能即将在下一版本实现", "功能开发中",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // INotifyPropertyChanged 实现
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // 直接绑定到单例设置
        public bool IsBackgroundImageEnabled
        {
            get => AppSettings.Instance.IsBackgroundImageEnabled;
            set => AppSettings.Instance.IsBackgroundImageEnabled = value;
        }

        public bool IsDarkTheme
        {
            get => AppSettings.Instance.IsDarkTheme;
            set => AppSettings.Instance.IsDarkTheme = value;
        }


    }
}