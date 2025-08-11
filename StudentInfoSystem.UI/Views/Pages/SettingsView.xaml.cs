using StudentInfoSystem.UI.Models;
using StudentInfoSystem.UI.ViewModels;
using System;
using System.Windows.Controls;
using System.Windows.Data;

namespace StudentInfoSystem.UI.Views.Pages
{
    public partial class SettingsView : UserControl
    {
        public SettingsView(AppSettings settings)
        {
            InitializeComponent();
            DataContext = new SettingsViewModel(settings);
        }
    }

    // 辅助转换器 - 用于主题选择
    public class EqualityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value != null && value.Equals(parameter);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value != null && (bool)value ? parameter : Binding.DoNothing;
        }
    }

    // 辅助转换器 - 用于主题模式显示
    public class BoolToThemeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? "深色主题" : "浅色主题";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}