using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views;
using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.File;
using Serilog.Sinks.Debug;
using StudentInfoSystem.Core.Models;

using System.IO;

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
                splashScreen.Close();
                Application.Current.MainWindow?.Show();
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

        // 创建主窗口但不显示
        var mainWindow = new MainWindow { };
        Application.Current.MainWindow = mainWindow;
    }
}
