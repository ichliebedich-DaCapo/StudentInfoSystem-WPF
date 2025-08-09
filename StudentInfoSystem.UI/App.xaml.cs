using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace StudentInfoSystem.UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private Bootstrapper? _bootstrapper;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 配置依赖注入
            // 初始化DI容器
            _bootstrapper = new Bootstrapper();
            _bootstrapper.Start();

        }

        protected override void OnExit(ExitEventArgs e)
        {
            _bootstrapper?.Stop();
            base.OnExit(e);
        }
    }

}
