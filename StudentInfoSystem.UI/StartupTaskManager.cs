using StudentInfoSystem.UI.Views;
using System;
using System.Diagnostics;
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

            // 2. 启动粒子动画（UI线程）
            Application.Current.Dispatcher.Invoke(() => _splashScreen.StartParticleConvergence());

            // 阶段1: 仅等待粒子动画完成（不启动后台任务）
            await particleAnimationTask.Task;

            // 立即启动卡片动画
            Application.Current.Dispatcher.Invoke(() => _splashScreen.StartCardFormation());

            // 阶段2: 并行执行后台任务和等待卡片动画
            await Task.WhenAll(ExecuteBackgroundTask(20, "启动模块...", () => {
                // 在后台线程执行耗时操作
                _startTime = DateTime.Now;
                var bootstrapper = new Bootstrapper();
                bootstrapper.Start();
            }),
                cardAnimationTask.Task
            );


            // 阶段3: 更新进度（主线程操作）
            await ExecuteUiTask(40, "加载资源...", () => ThemeService.PreloadResources());

            // 阶段4: 主窗口初始化（增加中间进度）
            await ExecuteUiTask(60, "准备主界面...", () =>
            {
                _mainWindowInitializer();
                // 增加中间进度点
                UpdateProgress(70, "初始化界面组件...");
            });

            // 阶段4: 确保最小显示时间（增加进度动画）
            var elapsed = DateTime.Now - _startTime;
            var minDisplayTime = TimeSpan.FromSeconds(3);
            var remaining = minDisplayTime - elapsed;
            if (remaining > TimeSpan.Zero)
            {
                for (int i = 81; i <= 99; i += 1)
                {
                    await Task.WhenAll(UpdateProgressAsync(i, $"启动中...({i}%)"),
                        Task.Delay(50)
                        );
                }
            }


            await Task.WhenAll(ExecuteUiTask(100, "启动完成", () => {
                _postLoadActions?.Invoke();
            }),
                Task.Delay(200)
             );
        }

        private void UpdateProgress(int progress, string message = "")
        {
            // 通过UI线程更新进度

            Application.Current.Dispatcher.Invoke(() =>
            {
                _splashScreen.UpdateProgress(progress);
                // 如果需要更新状态文本，在此处添加
            });
        }
        private async Task UpdateProgressAsync(int progress, string message = "")
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                _splashScreen.UpdateProgress(progress);
                // 如果需要更新状态文本，在此处添加
            });
        }

        // 辅助方法：后台线程执行
        private async Task ExecuteBackgroundTask(int progress, string message, Action action)
        {
            // UI更新仍在主线程
            await Application.Current.Dispatcher.InvokeAsync(() =>
                UpdateProgress(progress, message)
            );
            // 耗时操作移出UI线程
            await Task.Run(action);
        }

        // 辅助方法：UI线程执行
        private async Task ExecuteUiTask(int progress, string message, Action action)
        {
            async Task tempUITask()
            {
                await Application.Current.Dispatcher.InvokeAsync(action);
            }
            // 确保每一个进度都必须能看到
            await Task.WhenAll( UpdateProgressAsync(progress, message),
                tempUITask(),
                Task.Delay(200)
                );
        }
    }
}