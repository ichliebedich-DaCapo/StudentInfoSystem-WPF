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
        private IServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 配置依赖注入
            var bootstrapper = new Bootstrapper();
            _serviceProvider = bootstrapper.ConfigureServices();

        }
    }

}
