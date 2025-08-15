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
            Action mainWindowInitializer,
            Action postLoadActions)
        {
            // 创建启动窗口
            _splashScreen = new SplashScreenWindow();
            _splashScreen.Show();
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

            // 轮询状态 + 事件双重保障
            while (!_splashScreen.IsParticleAnimationCompleted)
            {
                await Task.Delay(100);
                if (particleAnimationTask.Task.IsCompleted) break;
            }

            // 阶段1: 仅等待粒子动画完成（不启动后台任务）
            await particleAnimationTask.Task;
            Debug.WriteLine("StartupManager收到粒子动画完成");

            // 立即启动卡片动画
            Application.Current.Dispatcher.Invoke(() => _splashScreen.StartCardFormation());

            // 阶段2: 并行执行后台任务和等待卡片动画
            await Task.WhenAll(
                Task.Run(() => // 在后台线程执行耗时操作
                {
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
            await ExecuteUiTask(80, "最后检查...", async () =>
            {
                var elapsed = DateTime.Now - _startTime;
                var minDisplayTime = TimeSpan.FromSeconds(3);
                var remaining = minDisplayTime - elapsed;

                if (remaining > TimeSpan.Zero)
                {
                    // 平滑增加进度（每100ms增加1%）
                    for (int i = 81; i <= 99; i++)
                    {
                        
                        UpdateProgress(i, $"启动中...({i}%)");
                        await Task.Delay(100);
                    }
                }
            });

            await ExecuteUiTask(100, "启动完成", async () => {
                await Task.Delay(200);
                _postLoadActions?.Invoke();
                _splashScreen.Close();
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
            // 耗时操作移出UI线程
            await Task.Run(action);

            // UI更新仍在主线程
            await Application.Current.Dispatcher.InvokeAsync(() =>
                UpdateProgress(progress, message)
            );
        }

        // 辅助方法：UI线程执行
        private async Task ExecuteUiTask(int progress, string message, Action action)
        {
            UpdateProgress(progress, message);
            await Application.Current.Dispatcher.InvokeAsync(action);
        }
    }
}