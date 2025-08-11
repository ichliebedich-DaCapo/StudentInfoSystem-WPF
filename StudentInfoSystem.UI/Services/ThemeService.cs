using System.Windows;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Services;


public static class ThemeService
{
    public static void ApplyTheme(bool isDarkTheme)
    {
        var app = Application.Current;

        // 清除现有主题资源
        app.Resources.MergedDictionaries.Clear();

        // 加载新主题
        var themeUri = isDarkTheme
            ? new Uri("/Resources/Themes/DarkTheme.xaml", UriKind.Relative)
            : new Uri("/Resources/Themes/LightTheme.xaml", UriKind.Relative);

        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = themeUri });

        // 手动设置Material Design主题
        if (isDarkTheme)
        {
            // 深色主题
            Application.Current.Resources["PrimaryHueMidBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BB86FC"));
            Application.Current.Resources["PrimaryHueMidForeground"] = Brushes.White;
        }
        else
        {
            // 浅色主题
            Application.Current.Resources["PrimaryHueMidBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6200EE"));
            Application.Current.Resources["PrimaryHueMidForeground"] = Brushes.White;
        }
    }

    private static void LoadThemeFromJson(Uri themeUri)
    {
        // 实际应用中应从JSON文件加载
        // 这里简化为直接创建资源

        var themeDict = new ResourceDictionary();

        if (themeUri.ToString().Contains("DarkTheme"))
        {
            // 深色主题
            themeDict.Add("PrimaryColor", Color.FromRgb(187, 134, 252));
            themeDict.Add("BackgroundColor", Color.FromRgb(18, 18, 18));
            themeDict.Add("GlassBrush", new SolidColorBrush(Color.FromArgb(96, 255, 255, 255)));
        }
        else
        {
            // 浅色主题
            themeDict.Add("PrimaryColor", Color.FromRgb(98, 0, 238));
            themeDict.Add("BackgroundColor", Color.FromRgb(245, 245, 245));
            themeDict.Add("GlassBrush", new SolidColorBrush(Color.FromArgb(32, 0, 0, 0)));
        }

        Application.Current.Resources.MergedDictionaries.Add(themeDict);
    }

    private static void UpdateGlassEffect(bool isDarkTheme)
    {
        var glassBrush = isDarkTheme
            ? new SolidColorBrush(Color.FromArgb(96, 255, 255, 255))
            : new SolidColorBrush(Color.FromArgb(32, 0, 0, 0));

        // 应用到所有玻璃效果控件
        foreach (Window window in Application.Current.Windows)
        {
            if (window.Template?.FindName("GlassBorder", window) is System.Windows.Controls.Border glassBorder)
            {
                glassBorder.Background = glassBrush;
            }
        }
    }
}