using StudentInfoSystem.UI.Views;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace StudentInfoSystem.UI.Services;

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

    public async Task StartAsync()
    {
        // 获取UI线程调度器
        var dispatcher = Application.Current.Dispatcher;

        // 任务1: 异步初始化DI（完全后台执行）
        await ExecuteBackgroundTask(20, "初始化系统模块...", () => {
            var bootstrapper = new Bootstrapper();
            bootstrapper.Start();
        });

        // 并行执行任务2和任务3
        var loadResourcesTask = ExecuteUiTask(40, "加载资源...", () => ThemeService.PreloadResources());
        var initMainWindowTask = ExecuteUiTask(60, "准备主界面...", _mainWindowInitializer);

        await Task.WhenAll(loadResourcesTask, initMainWindowTask);

        // 任务4: UI线程后续操作
        await ExecuteUiTask(90, "最后检查...", () => _postLoadActions?.Invoke());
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