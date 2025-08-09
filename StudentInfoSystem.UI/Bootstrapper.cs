using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.MockImplementations;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views;
using System.Windows.Navigation;

namespace StudentInfoSystem.UI
{
    public class Bootstrapper
    {
        public static IHost AppHost { get; private set; }

        public Bootstrapper()
        {
            AppHost = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // 注册Mock服务
                    services.AddSingleton<MockStudentService>();
                    services.AddSingleton<IMockable>(provider => provider.GetRequiredService<MockStudentService>());
                    services.AddSingleton<IStudentService>(provider => provider.GetRequiredService<MockStudentService>());

                    services.AddSingleton<MockQueryService>();
                    services.AddSingleton<IQueryService, MockQueryService>();

                    services.AddSingleton<MockStatisticsService>();
                    services.AddSingleton<IStatisticsService, MockStatisticsService>();

                    services.AddSingleton<MockRepository>();
                    services.AddSingleton<IRepository, MockRepository>();

                    // 注册视图模型
                    services.AddSingleton<MainViewModel>();
                    services.AddSingleton<StudentListViewModel>();
                    services.AddSingleton<SettingsViewModel>();
                    // 添加其他需要的ViewModel
                })
                .Build();
        }


        public void Start()
        {
            // 初始化模拟数据
            var mockService = AppHost.Services.GetRequiredService<IMockable>();
            mockService.InitializeMockData();

            // 启动主窗口
            var mainWindow = new MainWindow();
            mainWindow.DataContext = AppHost.Services.GetRequiredService<MainViewModel>();
            mainWindow.Show();
        }

        public void Stop()
        {
            AppHost.StopAsync();
        }
    }
}