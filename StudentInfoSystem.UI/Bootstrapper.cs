using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Services;
using StudentInfoSystem.Core.Utils;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using System.Windows.Navigation;
//using StudentInfoSystem.UI.Services;
//using StudentInfoSystem.UI.ViewModels;

namespace StudentInfoSystem.UI
{
    public class Bootstrapper
    {
        public IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // 注册Core层服务
            services.AddSingleton<IStudentService, StudentServiceStub>();

            // 注册UI服务
            services.AddSingleton<ThemeService>();
            services.AddSingleton<NavigationService>();
            services.AddSingleton<DialogService>();

            // 注册视图模型
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<StudentListViewModel>();
            services.AddSingleton<SettingsViewModel>();

            return services.BuildServiceProvider();
        }
    }

    // 存根服务（正式开发中替换为真实实现）
    public class StudentServiceStub : IStudentService
    {
        public OperationResult AddStudent(Student student)
            => OperationResult.Success("添加成功");

        public OperationResult UpdateStudent(Student student)
            => OperationResult.Success("更新成功");

        public OperationResult DeleteStudent(string studentId)
            => OperationResult.Success("删除成功");
    }

    // 其他服务存根
    public class NavigationService { }
    public class DialogService { }
}