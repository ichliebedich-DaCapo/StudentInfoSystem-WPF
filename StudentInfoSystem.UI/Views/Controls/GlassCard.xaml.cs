using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace StudentInfoSystem.UI.Views.Controls
{
    public partial class GlassCard : ContentControl
    {
        static GlassCard()
        {
            // 添加FrameworkElement基类引用
            DefaultStyleKeyProperty.OverrideMetadata(typeof(GlassCard),
                new FrameworkPropertyMetadata(typeof(GlassCard)));
        }

        // 圆角半径依赖属性
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(GlassCard),
                new PropertyMetadata(new CornerRadius(10)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        // 玻璃模糊半径依赖属性
        public static readonly DependencyProperty BlurRadiusProperty =
            DependencyProperty.Register(
                nameof(BlurRadius),
                typeof(double),
                typeof(GlassCard),
                new PropertyMetadata(10.0));

        public double BlurRadius
        {
            get => (double)GetValue(BlurRadiusProperty);
            set => SetValue(BlurRadiusProperty, value);
        }

        // 玻璃色调依赖属性
        public static readonly DependencyProperty TintColorProperty =
            DependencyProperty.Register(
                nameof(TintColor),
                typeof(Color),
                typeof(GlassCard),
                new PropertyMetadata(Colors.White));

        public Color TintColor
        {
            get => (Color)GetValue(TintColorProperty);
            set => SetValue(TintColorProperty, value);
        }

        // 玻璃透明度依赖属性
        public static readonly DependencyProperty GlassOpacityProperty =
            DependencyProperty.Register(
                nameof(GlassOpacity),
                typeof(double),
                typeof(GlassCard),
                new PropertyMetadata(0.7));

        public double GlassOpacity
        {
            get => (double)GetValue(GlassOpacityProperty);
            set => SetValue(GlassOpacityProperty, value);
        }

        // 边缘灯光依赖属性
        public static readonly DependencyProperty EdgeGlowProperty =
            DependencyProperty.Register(
                nameof(EdgeGlow),
                typeof(Color),
                typeof(GlassCard),
                new PropertyMetadata(Color.FromArgb(30, 255, 255, 255)));

        public Color EdgeGlow
        {
            get => (Color)GetValue(EdgeGlowProperty);
            set => SetValue(EdgeGlowProperty, value);
        }
    }
}