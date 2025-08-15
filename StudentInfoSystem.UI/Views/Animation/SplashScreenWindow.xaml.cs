using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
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
        private const int CardDurationMs = 1200; // 延长卡片动画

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
            // 确保卡片在动画前可见
            Card.Opacity = 1;

            // 关键修复：设置变换中心为卡片中心
            Card.RenderTransformOrigin = new Point(0.5, 0.5);

            // 初始状态：卡片尺寸为0（从中心缩放）
            Card.RenderTransform = new ScaleTransform(0.1, 0.1);

            // 缩放动画（从0到1）
            var scaleAnimation = new DoubleAnimation(0.1, 1, TimeSpan.FromMilliseconds(CardDurationMs))
            {
                EasingFunction = new ElasticEase { Oscillations = 2, Springiness = 6 }
            };

            scaleAnimation.Completed += (s, e) => {
                ProgressTrack.Opacity = 1;
                _cardAnimationCompleted = true;
                CardAnimationCompleted?.Invoke();
            };

            // 同时执行淡入和缩放
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(CardDurationMs));
            Card.BeginAnimation(OpacityProperty, fadeIn);
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);

            // 启动Logo光晕动画
            StartLogoGlowAnimation();
        }

        // Logo光晕动画
        private void StartLogoGlowAnimation()
        {
            // 获取光晕层
            var glowLayer = FindName("GlowLayer") as Border;
            var glowBlur = FindName("GlowBlur") as BlurEffect;
            if (glowLayer == null || glowBlur == null) return;

            // 创建光晕背景动画（蓝紫渐变）
            var colorAnimation = new ColorAnimation
            {
                From = Colors.Transparent,
                To = Color.FromArgb(150, 138, 43, 226), // 半透明紫色
                Duration = TimeSpan.FromSeconds(1),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase()
            };

            // 创建模糊半径动画（脉动效果）
            var blurAnimation = new DoubleAnimation
            {
                From = 0,
                To = 25,
                Duration = TimeSpan.FromSeconds(1.2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            // 创建不透明度动画（增强效果）
            var opacityAnimation = new DoubleAnimation
            {
                From = 0.3,
                To = 0.8,
                Duration = TimeSpan.FromSeconds(1.5),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            // 设置光晕背景
            var brush = new SolidColorBrush();
            glowLayer.Background = brush;

            // 启动动画
            glowLayer.BeginAnimation(OpacityProperty, opacityAnimation);
            brush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
            glowBlur.BeginAnimation(BlurEffect.RadiusProperty, blurAnimation);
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