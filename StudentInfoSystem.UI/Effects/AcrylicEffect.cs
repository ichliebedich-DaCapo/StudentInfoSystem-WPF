using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace StudentInfoSystem.UI.Effects
{
    public static class AcrylicEffect
    {
        public static void Apply(Window window, Color tintColor, double opacity = 0.8)
        {
            var blur = new BlurEffect { Radius = 20 };
            var color = Color.FromArgb((byte)(opacity * 255), tintColor.R, tintColor.G, tintColor.B);

            window.Background = new SolidColorBrush(color);
            window.Effect = blur;
            window.Opacity = opacity;
        }
    }
}