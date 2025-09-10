using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using StudentInfoSystem.Core.Data.DbContexts;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.MockImplementations;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views;
using StudentInfoSystem.Core.Models;
using System.Windows.Navigation;

namespace StudentInfoSystem.UI;

public class Bootstrapper
{
    public static IHost AppHost { get; private set; }

    public Bootstrapper()
    {
        // 依赖注入  单例模式
        AppHost = Host.CreateDefaultBuilder().UseSerilog()
            .ConfigureServices((context, services) =>
            {
                // 注册数据库
                services.AddDbContext<AppDbContext>();

                // 注册学生服务
                services.AddScoped<MockStudentService>(); // 改为 Scoped 生命周期
                services.AddScoped<IStudentService>(provider => provider.GetRequiredService<MockStudentService>());

                // 注册统计服务
                services.AddSingleton<MockStatisticsService>();
                services.AddSingleton<IStatisticsService, MockStatisticsService>();

                // 注册设置
                services.AddSingleton<AppSettings>(_ => AppSettings.Instance); // 强制使用单例

                // 添加自动保存服务
                services.AddSingleton<AutoSaveService>();
                services.AddSingleton<IHostedService>(provider => provider.GetRequiredService<AutoSaveService>());

                // 注册视图模型
                //services.AddSingleton<MainWindowViewModel>();
                services.AddSingleton<StudentListViewModel>();
                // 添加其他需要的ViewModel
            })
            .Build();
    }

    // 启动后台服务
    public void Start()
    {
        AppHost.StartAsync().GetAwaiter().GetResult(); // 启动主机
    }
    // 停止后台服务
    public void Stop()
    {
        Log.Information("正在停止应用程序...");
        AppHost.StopAsync().GetAwaiter().GetResult();
    }
}