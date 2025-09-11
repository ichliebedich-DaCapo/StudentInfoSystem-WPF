using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Debug;
using Serilog.Sinks.File;
using SkiaSharp;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views;
using StudentInfoSystem.UI.Views.Pages;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace StudentInfoSystem.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private StartupTaskManager? _taskManager;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // 创建启动窗口
        var splashScreen = new SplashScreenWindow();
        splashScreen.Show();

        // 配置 Serilog
        var loggerConfig = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext();

        // 只在调试模式下添加Debug和Console输出
#if DEBUG
        loggerConfig.WriteTo.Debug();
#endif

        // 始终添加文件输出（适用于所有配置）
        loggerConfig.WriteTo.File(
                path: Path.Combine("Logs", "log-.txt"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}");

        Log.Logger = loggerConfig.CreateLogger();

        // 创建任务管理器
        _taskManager = new StartupTaskManager(
            splashScreen,
            InitializeMainWindow,
            () => {
                // 启动后执行的操作
                ThemeService.ApplyTheme(AppSettings.Instance.IsDarkTheme);

                // 立即关闭启动窗口
                splashScreen.Close();

                // 检查是否已登录
                if (AppSettings.Instance.RememberedAccount != null)
                {
                    // 已登录，直接显示主窗口
                    Application.Current.MainWindow?.Show();
                    Application.Current.MainWindow?.Activate(); // 激活窗口获得焦点
                }
                else
                {
                    // 未登录，显示登录窗口（标记为非启动过程）
                    var loginWindow = new LoginWindow { IsDuringStartup = false };
                    loginWindow.LoginSuccess += (user) =>
                    {
                        loginWindow.Close();
                        // 立即显示主窗口，不需要额外初始化
                        Application.Current.MainWindow?.Show();
                        Application.Current.MainWindow?.Activate();
                    };
                    loginWindow.Show();
                }
            }
        );

        // 在后台线程启动加载
        Task.Run( () => _taskManager.StartAsync());
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _taskManager?.Stop();
        Log.CloseAndFlush(); // 确保所有日志都被写入
        base.OnExit(e);
    }

    // 主窗口初始化方法
    private void InitializeMainWindow()
    {
        // 配置LiveCharts 全局设置字体
        LiveCharts.Configure(config => config.HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('汉')));

        // 创建主窗口但不显示 - 使用Dispatcher确保在主线程创建
        Dispatcher.Invoke(() =>
        {
            var mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;

            // 预加载和初始化主窗口内容
            mainWindow.IsVisibleChanged += (s, e) =>
            {
                if (mainWindow.IsVisible)
                {
                    // 窗口显示后的初始化工作
                    Log.Information("主窗口已显示");
                }
            };
        });
    }
}
