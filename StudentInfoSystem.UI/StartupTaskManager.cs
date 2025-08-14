using StudentInfoSystem.UI.Views;
using System;
using System.ComponentModel;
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

        public StartupTaskManager(
            SplashScreenWindow splashScreen,
            Action mainWindowInitializer,
            Action postLoadActions = null)
        {
            _splashScreen = splashScreen;
            _mainWindowInitializer = mainWindowInitializer;
            _postLoadActions = postLoadActions;
        }

        public void Start()
        {
            // 获取UI线程调度器
            var dispatcher = Application.Current.Dispatcher;

            // 任务1: 初始化依赖注入
            UpdateProgress(20, "初始化系统模块...");
            var bootstrapper = new Bootstrapper();

            // 使用UI线程调度器执行Bootstrapper
            dispatcher.Invoke(() => {
                bootstrapper.Start();
            });

            // 任务2: 预加载资源
            UpdateProgress(40, "加载资源...");
            dispatcher.Invoke(() => ThemeService.PreloadResources());

            // 任务3: 初始化主窗口（在UI线程）
            UpdateProgress(70, "准备主界面...");
            dispatcher.Invoke(_mainWindowInitializer);

            // 任务4: 执行附加初始化
            UpdateProgress(90, "最后检查...");
            dispatcher.Invoke(() => _postLoadActions?.Invoke());
        }

        private void UpdateProgress(int progress, string message = "")
        {
            // 通过UI线程更新进度
            _splashScreen.Dispatcher.Invoke(() => {
                _splashScreen.UpdateProgress(progress);
                if (!string.IsNullOrEmpty(message))
                {
                    // 更新状态文本
                }
            });
        }
    }
}