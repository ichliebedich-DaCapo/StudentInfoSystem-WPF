using System;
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
        public event Action ParticleAnimationCompleted;
        public event Action CardAnimationCompleted;

        // 添加动画完成标志
        private bool _particleAnimationCompleted;
        private bool _cardAnimationCompleted;

        // 修改动画时间常量
        private const int ParticleDurationMs = 1500; // 延长粒子动画
        private const int CardFormationDelayMs = 1600; // 增加延迟
        private const int CardDurationMs = 1000; // 延长卡片动画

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
            // 重置状态
            _particleAnimationCompleted = false;
            _cardAnimationCompleted = false;

            // 0. 初始隐藏卡片和进度条（重要！）
            Card.Opacity = 0;
            ProgressTrack.Opacity = 0;

            // 1. 粒子汇聚动画
            StartParticleConvergence();

            // 2. 卡片形成动画（延迟启动）
            var cardTimer = new DispatcherTimer();
            cardTimer.Interval = TimeSpan.FromMilliseconds(CardFormationDelayMs);
            cardTimer.Tick += (s, e) =>
            {
                cardTimer.Stop();
                StartCardFormation();
            };
            cardTimer.Start();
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
            var particles = new[] { Particle1, Particle2, Particle3, Particle4, Particle5, Particle6 };

            // 添加动画完成回调
            var completionCount = 0;
            EventHandler completionHandler = null;
            completionHandler = (s, e) =>
            {
                if (++completionCount == 6)
                {
                    _particleAnimationCompleted = true;
                    ParticleAnimationCompleted?.Invoke(); // 触发事件

                    // 粒子完成后显示进度条
                    ProgressTrack.BeginAnimation(OpacityProperty,
                        new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300)));
                }
            };

            // 创建汇聚动画
            var centerX = 350; // 卡片中心X
            var centerY = 300; // 卡片中心Y

            foreach (var particle in particles)
            {
                // 淡入
                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
                particle.BeginAnimation(Ellipse.OpacityProperty, fadeIn);

                // 移动+缩放 - 使用弹性缓动函数使动画更明显
                var x = Canvas.GetLeft(particle);
                var y = Canvas.GetTop(particle);

                var moveX = new DoubleAnimation(x, centerX, TimeSpan.FromMilliseconds(ParticleDurationMs))
                {
                    EasingFunction = new ElasticEase { Oscillations = 1, Springiness = 4 }
                };

                var moveY = new DoubleAnimation(y, centerY, TimeSpan.FromMilliseconds(ParticleDurationMs))
                {
                    EasingFunction = new ElasticEase { Oscillations = 1, Springiness = 4 }
                };

                var scale = new DoubleAnimation(1, 0.1, TimeSpan.FromMilliseconds(ParticleDurationMs));

                particle.BeginAnimation(Canvas.LeftProperty, moveX);
                particle.BeginAnimation(Canvas.TopProperty, moveY);
                particle.RenderTransform = new ScaleTransform();
                particle.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scale);
                particle.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scale);

                // 添加动画完成事件
                scale.Completed += completionHandler;
            }
        }

        private void StartCardFormation()
        {
            var particles = new[] { Particle1, Particle2, Particle3, Particle4, Particle5, Particle6 };

            // 确保粒子动画已完成
            if (!_particleAnimationCompleted)
            {
                // 强行完成粒子动画
                foreach (var particle in particles)
                {
                    particle.Opacity = 0;
                }
                _particleAnimationCompleted = true;
                ParticleAnimationCompleted?.Invoke();
            }

            // 修改卡片初始化状态（原代码会导致突变）
            Card.Opacity = 1;
            Card.RenderTransform = new ScaleTransform(0.1, 0.1); // 从10%大小开始动画

            // 增强动画流畅性：添加粒子淡出效果
            var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(300));
            foreach (var particle in particles)
            {
                particle.BeginAnimation(OpacityProperty, fadeOut);
            }
            // 卡片缩放动画
            var scaleX = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(CardDurationMs))
            {
                EasingFunction = new BackEase { Amplitude = 0.3, EasingMode = EasingMode.EaseOut }
            };

            // 添加动画完成回调
            scaleX.Completed += (s, e) =>
            {
                // 确保进度条可见
                ProgressTrack.Opacity = 1;

                _cardAnimationCompleted = true;
                CardAnimationCompleted?.Invoke();
            };

            // 卡片淡入动画
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(CardDurationMs));
            Card.BeginAnimation(OpacityProperty, fadeIn);

            // 应用缩放动画
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            Card.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleX.Clone());

            // 启动光效动画（在卡片形成后启动）
            StartGlowAnimation();
        }

        private void StartGlowAnimation()
        {
            // 确保光效可见
            GlowEffect.Opacity = 1;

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
            var progressWidth = value * 3;
            _progressAnimation.To = progressWidth;
            ProgressText.Text = $"{value:0}%"; // 更新百分比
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