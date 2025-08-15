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

        private const int ParticleCount = 30;
        private readonly List<Ellipse> _particles = new();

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

            InitializeParticles();
        }
        private void InitializeParticles()
        {
            var random = new Random();
            for (int i = 0; i < ParticleCount; i++)
            {
                var ellipse = new Ellipse
                {
                    Width = random.Next(2, 8),
                    Height = random.Next(2, 8),
                    Opacity = 0,
                    RenderTransform = new ScaleTransform(),
                    Fill = new RadialGradientBrush
                    {
                        GradientStops =
                {
                    new GradientStop(Color.FromArgb(180, 3, 218, 198), 0),
                    new GradientStop(Color.FromArgb(100, 187, 134, 252), 0.5),
                    new GradientStop(Colors.Transparent, 1)
                }
                    }
                };

                ParticleContainer.Items.Add(ellipse);
                _particles.Add(ellipse);
            }
        }
        public void StartParticleConvergence()
        {
            const int spreadRadius = 150;
            var centerX = Width / 2;
            var centerY = Height / 2;
            var random = new Random();

            // 动画完成计数器
            int completedCount = 0;

            foreach (var particle in _particles)
            {
                double startX = centerX + random.Next(-spreadRadius, spreadRadius);
                double startY = centerY + random.Next(-spreadRadius, spreadRadius);

                Canvas.SetLeft(particle, startX);
                Canvas.SetTop(particle, startY);
                particle.Opacity = 1;

                var storyboard = new Storyboard();

                // X轴移动
                var moveX = new DoubleAnimation(startX, centerX,
                    TimeSpan.FromMilliseconds(random.Next(800, 1200)))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                // Y轴移动
                var moveY = new DoubleAnimation(startY, centerY,
                    TimeSpan.FromMilliseconds(random.Next(1000, 1400)))
                {
                    EasingFunction = new CircleEase { EasingMode = EasingMode.EaseIn }
                };

                // 淡入淡出效果
                var fade = new DoubleAnimationUsingKeyFrames();
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(300))));
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(700))));
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(1000))));

                // 关键修复：创建两个独立的缩放动画
                var scaleX = new DoubleAnimation(1, 0.2,
                    TimeSpan.FromMilliseconds(random.Next(800, 1200)));

                var scaleY = new DoubleAnimation(1, 0.2,
                    TimeSpan.FromMilliseconds(random.Next(800, 1200)));

                // 添加到故事板
                storyboard.Children.Add(moveX);
                storyboard.Children.Add(moveY);
                storyboard.Children.Add(fade);
                storyboard.Children.Add(scaleX);
                storyboard.Children.Add(scaleY);

                Storyboard.SetTarget(moveX, particle);
                Storyboard.SetTarget(moveY, particle);
                Storyboard.SetTarget(fade, particle);
                Storyboard.SetTarget(scaleX, particle.RenderTransform);
                Storyboard.SetTarget(scaleY, particle.RenderTransform);

                Storyboard.SetTargetProperty(moveX, new PropertyPath(Canvas.LeftProperty));
                Storyboard.SetTargetProperty(moveY, new PropertyPath(Canvas.TopProperty));
                Storyboard.SetTargetProperty(fade, new PropertyPath(OpacityProperty));

                // 关键修复：分别设置X和Y的缩放路径
                Storyboard.SetTargetProperty(scaleX, new PropertyPath(ScaleTransform.ScaleXProperty));
                Storyboard.SetTargetProperty(scaleY, new PropertyPath(ScaleTransform.ScaleYProperty));

                // 随机延迟启动
                storyboard.BeginTime = TimeSpan.FromMilliseconds(random.Next(0, 300));

                // 添加完成回调
                storyboard.Completed += (s, e) =>
                {
                    if (Interlocked.Increment(ref completedCount) == _particles.Count)
                    {
                        Dispatcher.BeginInvoke(() => ParticleAnimationCompleted?.Invoke());
                    }
                };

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