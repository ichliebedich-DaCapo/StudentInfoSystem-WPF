// SplashScreenWindow.xaml.cs
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace StudentInfoSystem.UI.Views
{
    public partial class SplashScreenWindow : Window
    {
        public SplashScreenWindow()
        {
            InitializeComponent();
            StartAnimations();
        }

        private void StartAnimations()
        {
            // 主圆圈脉冲动画
            var pulseAnim = new DoubleAnimation(1, 1.5, TimeSpan.FromSeconds(1))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };
            mainCircleScale.BeginAnimation(ScaleTransform.ScaleXProperty, pulseAnim);
            mainCircleScale.BeginAnimation(ScaleTransform.ScaleYProperty, pulseAnim);

            // 粒子旋转动画
            var rotateAnim = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(3))
            {
                RepeatBehavior = RepeatBehavior.Forever
            };
            particleRotate.BeginAnimation(RotateTransform.AngleProperty, rotateAnim);

            // 粒子缩放动画
            var particleScaleAnim = new DoubleAnimation(0.5, 1.2, TimeSpan.FromSeconds(0.8))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };
            particleScale.BeginAnimation(ScaleTransform.ScaleXProperty, particleScaleAnim);
            particleScale.BeginAnimation(ScaleTransform.ScaleYProperty, particleScaleAnim);
        }

        // 添加进度动画
        private readonly DoubleAnimation _progressAnimation = new()
        {
            Duration = TimeSpan.FromMilliseconds(500),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        public void UpdateProgress(double value)
        {
            // 使用动画过渡代替直接赋值
            _progressAnimation.To = value;
            LoadingProgress.BeginAnimation(RangeBase.ValueProperty, _progressAnimation);
        }
    }
}