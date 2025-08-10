using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;
using System.Windows.Input;
using System.Windows;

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

        private SolidColorBrush _selectedThemeColor;
        public SolidColorBrush SelectedThemeColor
        {
            get => _selectedThemeColor;
            set
            {
                if (SetField(ref _selectedThemeColor, value))
                {
                    // 应用主题颜色变更
                    ApplyThemeColor();
                }
            }
        }

        private bool _isDarkTheme;
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (SetField(ref _isDarkTheme, value))
                {
                    // 应用主题变更
                    ApplyTheme();
                }
            }
        }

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
            _selectedThemeColor = ThemeColors[0];
            _isDarkTheme = true; // 默认深色主题


            // 初始化命令
            ResetSettingsCommand = new RelayCommand(ResetSettings);
            ExportDataCommand = new RelayCommand(ExportData);
            ImportDataCommand = new RelayCommand(ImportData);
        }

        private void ApplyThemeColor()
        {
            if (SelectedThemeColor == null) return;

            // 获取当前资源字典
            var resources = Application.Current.Resources;

            // 更新主色调
            resources["PrimaryHueMidBrush"] = new SolidColorBrush(SelectedThemeColor.Color);
            resources["PrimaryHueMidForeground"] = Brushes.White;

            // 更新强调色
            var accentColor = Color.FromArgb(SelectedThemeColor.Color.A,
                (byte)(SelectedThemeColor.Color.R * 0.7),
                (byte)(SelectedThemeColor.Color.G * 0.7),
                (byte)(SelectedThemeColor.Color.B * 0.7));
            resources["SecondaryAccentBrush"] = new SolidColorBrush(accentColor);

            // 应用Material Design主题
            var paletteHelper = new PaletteHelper();
            var theme = paletteHelper.GetTheme();
            theme.SetPrimaryColor(SelectedThemeColor.Color);
            theme.SetSecondaryColor(accentColor);
            paletteHelper.SetTheme(theme);

            // 发送全局通知更新UI
            OnPropertyChanged(nameof(SelectedThemeColor));
        }

        private void ApplyTheme()
        {
            var paletteHelper = new PaletteHelper();
            var theme = paletteHelper.GetTheme();
            
            paletteHelper.SetTheme(theme);

            // 发送全局通知更新UI
            OnPropertyChanged(nameof(IsDarkTheme));
        }

        private void ResetSettings()
        {
            // 重置到默认设置
            SelectedThemeColor = ThemeColors[0];
            IsDarkTheme = true;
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
    }


}