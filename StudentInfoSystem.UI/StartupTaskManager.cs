using StudentInfoSystem.UI.Views;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace StudentInfoSystem.UI.Services
{
    public class StartupTaskManager
    {
        private readonly SplashScreenWindow _splashScreen;
        private readonly Action _mainWindowInitializer;
        private readonly Action _postLoadActions;
        private  DateTime _startTime;

        public StartupTaskManager(
            SplashScreenWindow splashScreen,
            Action mainWindowInitializer,
            Action postLoadActions)
        {
            _splashScreen = splashScreen;
            _mainWindowInitializer = mainWindowInitializer;
            _postLoadActions = postLoadActions;
        }

        public async Task StartAsync()
        {
            // 创建动画完成信号
            var particleAnimationTask = new TaskCompletionSource<bool>();
            var cardAnimationTask = new TaskCompletionSource<bool>();

            // 订阅动画完成事件
            _splashScreen.ParticleAnimationCompleted += () => particleAnimationTask.TrySetResult(true);
            _splashScreen.CardAnimationCompleted += () => cardAnimationTask.TrySetResult(true);

            // 阶段1: 后台初始化（等待粒子动画完成）
            await Task.WhenAll(
                ExecuteBackgroundTask(20, "初始化系统模块...", () =>
                {
                    _startTime = DateTime.Now;
                    var bootstrapper = new Bootstrapper();
                    bootstrapper.Start();
                }),
                particleAnimationTask.Task
            );

            // 阶段2: 资源加载（等待卡片动画完成）
            await Task.WhenAll(
                ExecuteUiTask(40, "加载资源...", () => ThemeService.PreloadResources()),
                cardAnimationTask.Task
            );

            // 阶段3: 主窗口初始化
            await ExecuteUiTask(60, "准备主界面...", _mainWindowInitializer);

            // 阶段4: 最终操作（确保最小显示时间）
            await ExecuteUiTask(80, "最后检查...", () =>
            {
                // 计算已经过的时间
                var elapsed = DateTime.Now - _startTime;
                // 确保至少显示3秒
                var minDisplayTime = TimeSpan.FromSeconds(3);

                if (elapsed < minDisplayTime)
                {
                    // 如果时间不足，等待剩余时间
                    Thread.Sleep(minDisplayTime - elapsed);
                }

                
            });

            await ExecuteUiTask(100, "启动完成", () => {
                Thread.Sleep(1000);
                _postLoadActions?.Invoke();
            });
        }

        private void UpdateProgress(int progress, string message = "")
        {
            // 通过UI线程更新进度
            _splashScreen.Dispatcher.Invoke(() =>
            {
                _splashScreen.UpdateProgress(progress);
                // 如果需要更新状态文本，在此处添加
            });
        }

        // 辅助方法：后台线程执行
        private async Task ExecuteBackgroundTask(int progress, string message, Action action)
        {
            UpdateProgress(progress, message);
            await Task.Run(action);
        }

        // 辅助方法：UI线程执行
        private async Task ExecuteUiTask(int progress, string message, Action action)
        {
            UpdateProgress(progress, message);
            await Application.Current.Dispatcher.InvokeAsync(action);
        }
    }
}