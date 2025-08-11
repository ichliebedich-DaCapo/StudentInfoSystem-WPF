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

        // 加载新主题资源字典
        var themeUri = isDarkTheme
            ? new Uri("/Resources/Themes/DarkTheme.xaml", UriKind.Relative)
            : new Uri("/Resources/Themes/LightTheme.xaml", UriKind.Relative);

        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = themeUri });

        // 添加按钮样式资源
        var buttonsUri = new Uri("/Resources/Styles/GlobalStyles.xaml", UriKind.Relative);
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = buttonsUri });
    }
}