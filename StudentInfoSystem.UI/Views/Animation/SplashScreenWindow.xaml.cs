// SplashScreenWindow.xaml.cs
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace StudentInfoSystem.UI.Views
{
    public partial class SplashScreenWindow : Window
    {
        private readonly DoubleAnimation _progressAnimation = new()
        {
            Duration = TimeSpan.FromMilliseconds(500),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        public SplashScreenWindow()
        {
            InitializeComponent();
            StartAnimations();
        }

        private void StartAnimations()
        {
            // 1. 粒子汇聚动画
            StartParticleConvergence();

            // 2. 卡片形成动画（延迟1.2秒启动）
            var cardTimer = new System.Windows.Threading.DispatcherTimer();
            cardTimer.Interval = TimeSpan.FromMilliseconds(1200);
            cardTimer.Tick += (s, e) =>
            {
                cardTimer.Stop();
                StartCardFormation();
            };
            cardTimer.Start();

            // 3. 启动光效动画
            StartGlowAnimation();
        }

        private void StartParticleConvergence()
        {
            // 设置粒子初始位置（屏幕边缘）
            SetParticlePosition(Particle1, 100, 100);
            SetParticlePosition(Particle2, 700, 100);
            SetParticlePosition(Particle3, 100, 500);
            SetParticlePosition(Particle4, 700, 500);
            SetParticlePosition(Particle5, 50, 300);
            SetParticlePosition(Particle6, 750, 300);

            // 创建汇聚动画
            var centerX = 350; // 卡片中心X
            var centerY = 300; // 卡片中心Y

            foreach (var particle in new[] { Particle1, Particle2, Particle3, Particle4, Particle5, Particle6 })
            {
                // 淡入
                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
                particle.BeginAnimation(Ellipse.OpacityProperty, fadeIn);

                // 移动+缩放
                var x = Canvas.GetLeft(particle);
                var y = Canvas.GetTop(particle);

                var moveX = new DoubleAnimation(x, centerX, TimeSpan.FromMilliseconds(1000));
                var moveY = new DoubleAnimation(y, centerY, TimeSpan.FromMilliseconds(1000));

                var scale = new DoubleAnimation(1, 0.1, TimeSpan.FromMilliseconds(1000));

                particle.BeginAnimation(Canvas.LeftProperty, moveX);
                particle.BeginAnimation(Canvas.TopProperty, moveY);
                particle.RenderTransform = new ScaleTransform();
                particle.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scale);
                particle.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scale);
            }
        }

        private void StartCardFormation()
        {
            // 卡片缩放动画
            var scaleX = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600));
            var scaleY = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600));

            Card.RenderTransformOrigin = new Point(0.5, 0.5);
            Card.RenderTransform = new ScaleTransform();
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);

            // 卡片淡入
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600));
            Card.BeginAnimation(OpacityProperty, fadeIn);

            // 隐藏粒子
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
            foreach (var particle in new[] { Particle1, Particle2, Particle3, Particle4, Particle5, Particle6 })
            {
                particle.BeginAnimation(Ellipse.OpacityProperty, fadeOut);
            }
        }

        private void StartGlowAnimation()
        {
            // 光效移动动画
            var glowMove = new DoubleAnimation(-20, 320, TimeSpan.FromSeconds(1.5))
            {
                RepeatBehavior = RepeatBehavior.Forever,
                AutoReverse = true
            };

            GlowEffect.BeginAnimation(Canvas.LeftProperty, glowMove);
        }

        public void UpdateProgress(double value)
        {
            // 更新进度条宽度（0-300范围）
            var progressWidth = value * 300;
            _progressAnimation.To = progressWidth;
            ProgressTrack.BeginAnimation(WidthProperty, _progressAnimation);
        }

        private void SetParticlePosition(Ellipse particle, double x, double y)
        {
            Canvas.SetLeft(particle, x);
            Canvas.SetTop(particle, y);
        }
    }
}