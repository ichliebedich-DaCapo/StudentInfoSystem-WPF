using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace StudentInfoSystem.UI.Views
{
    public partial class SplashScreenWindow : Window
    {
        // 添加公共事件
        public event Action? ParticleAnimationCompleted;
        public event Action? CardAnimationCompleted;

        // 添加动画完成标志
        private bool _particleAnimationCompleted;
        private bool _cardAnimationCompleted;

        // 修改动画时间常量
        private const int ParticleDurationMs = 1500; // 延长粒子动画
        private const int CardFormationDelayMs = 1500; // 增加延迟
        private const int CardDurationMs = 1000; // 延长卡片动画

        private readonly DoubleAnimation _progressAnimation = new()
        {
            Duration = TimeSpan.FromMilliseconds(500),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        public SplashScreenWindow()
        {
            InitializeComponent();
            // 设置启动画面居中
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            // 重置状态
            _particleAnimationCompleted = false;
            _cardAnimationCompleted = false;

            // 初始隐藏卡片和进度条（重要！）
            Card.Opacity = 0;
            ProgressTrack.Opacity = 0;
        }
        public void StartParticleConvergence()
        {
            // 设置粒子初始位置（屏幕边缘）
            SetParticlePosition(Particle1, 100, 100);
            SetParticlePosition(Particle2, 700, 100);
            SetParticlePosition(Particle3, 100, 500);
            SetParticlePosition(Particle4, 700, 500);
            SetParticlePosition(Particle5, 50, 300);
            SetParticlePosition(Particle6, 750, 300);
            var particles = new[] { Particle1, Particle2, Particle3, Particle4, Particle5, Particle6 };

            foreach (var particle in particles)
            {
                // 预先设置好所有变换属性
                particle.RenderTransform = new ScaleTransform();
                particle.Opacity = 1;
            }

            // 添加动画完成回调
            // 重置计数器
            int _particlesCompletedCount = 0;

            // 正确计算窗口中心
            double centerX = this.Width / 2;
            double centerY = this.Height / 2;

            foreach (var particle in particles)
            {
                // 创建组合动画故事板
                var storyboard = new Storyboard();

                // 移动动画（X轴）
                var moveX = new DoubleAnimation(Canvas.GetLeft(particle), centerX,
                    TimeSpan.FromMilliseconds(ParticleDurationMs))
                {
                    EasingFunction = new ElasticEase { Oscillations = 1, Springiness = 4 }
                };
                Storyboard.SetTarget(moveX, particle);
                Storyboard.SetTargetProperty(moveX, new PropertyPath(Canvas.LeftProperty));

                // 移动动画（Y轴）
                var moveY = moveX.Clone();
                moveY.To = centerY;
                Storyboard.SetTarget(moveY, particle);
                Storyboard.SetTargetProperty(moveY, new PropertyPath(Canvas.TopProperty));

                // 缩放动画
                var scale = new DoubleAnimation(1, 0.1, TimeSpan.FromMilliseconds(ParticleDurationMs));
                var transform = new ScaleTransform();
                particle.RenderTransform = transform;
                Storyboard.SetTarget(scale, transform);
                Storyboard.SetTargetProperty(scale, new PropertyPath(ScaleTransform.ScaleXProperty));

                // 添加到故事板
                storyboard.Children.Add(moveX);
                storyboard.Children.Add(moveY);
                storyboard.Children.Add(scale);

                // 监听故事板完成事件
                storyboard.Completed += (s, e) =>
                {
                    if (Interlocked.Increment(ref _particlesCompletedCount) == particles.Length)
                    {
                        Dispatcher.BeginInvoke(() =>
                        {
                            // 关闭所有粒子效果
                            foreach (var particle in particles)
                            {
                                particle.Opacity = 0;
                            }
                            ParticleAnimationCompleted?.Invoke();
                        });
                    }
                };

                // 启动故事板
                storyboard.Begin();
            }
        }

        public void StartCardFormation()
        {
            Card.Opacity = 1;
            Card.RenderTransform = new ScaleTransform(0.1, 0.1);

            // 卡片缩放动画
            var scaleX = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(CardDurationMs))
            {
                EasingFunction = new BackEase { Amplitude = 0.3, EasingMode = EasingMode.EaseOut }
            };

            scaleX.Completed += (s, e) =>
            {
                ProgressTrack.Opacity = 1;
                _cardAnimationCompleted = true;
                CardAnimationCompleted?.Invoke();
            };
            StartGlowAnimation();

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(CardDurationMs));
            Card.BeginAnimation(OpacityProperty, fadeIn);
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleX.Clone());
 
        }
        private void StartGlowAnimation()
        {
            // 修复：使用正确的名称"LogoContainer"
            Grid? glowContainer = FindName("LogoContainer") as Grid;

            // 创建呼吸动画
            var glowAnimation = new DoubleAnimation
            {
                From = 0.7,
                To = 1.0,
                Duration = TimeSpan.FromSeconds(1.5),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            // 应用动画到所有发光层
            if (glowContainer != null)
            {
                // 遍历容器内的Border元素（光晕层）
                foreach (var child in glowContainer.Children.OfType<Border>())
                {
                    // 排除Logo主体层（第三层）
                    if (child.Name != "LogoBorder")
                    {
                        child.BeginAnimation(OpacityProperty, glowAnimation);
                    }
                }
            }
        }

        public void UpdateProgress(double value, string message = "")
        {
            // 更新进度条宽度（0-300范围）
            var progressWidth = value * 3;
            _progressAnimation.To = progressWidth;
            ProgressText.Text = $"{value:0}%"; // 更新百分比
            StatusTextBlock.Text = message;
            // 添加光效位置同步
            Canvas.SetLeft(GlowEffect, value * 300 - 10);
            ProgressTrack.BeginAnimation(WidthProperty, _progressAnimation);
        }

        private void SetParticlePosition(Ellipse particle, double x, double y)
        {
            Canvas.SetLeft(particle, x);
            Canvas.SetTop(particle, y);
        }
    }
}