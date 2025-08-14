using System.Windows;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Services;


public static class ThemeService
{


    public static void ApplyTheme(bool isDarkTheme)
    {
        var app = Application.Current;

        // 只移除动态资源（主题和GlobalStyles），避免样式不存在导致抛出异常
        var dynamicResources = app.Resources.MergedDictionaries
            .Where(d => d.Source != null && (
                d.Source.ToString().Contains("Resources/Themes/") ||
                d.Source.ToString().Contains("Resources/Shared/")
            )).ToList();

        // 先添加新主题再移除旧资源，避免空窗期
        foreach (var resource in dynamicResources)
        {
            app.Resources.MergedDictionaries.Remove(resource);
        }

        // 添加新主题资源
        var themeUri = isDarkTheme
            ? new Uri("/Resources/Themes/DarkTheme.xaml", UriKind.Relative)
            : new Uri("/Resources/Themes/LightTheme.xaml", UriKind.Relative);
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = themeUri });

        // 添加GlobalStyles
        var globalUri = new Uri("/Resources/Shared/GlobalStyles.xaml", UriKind.Relative);
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = globalUri });
    }
}