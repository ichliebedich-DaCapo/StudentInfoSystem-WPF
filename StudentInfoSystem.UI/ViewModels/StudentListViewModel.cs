using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.Core.Models;
using StudentInfoSystem.Core.Models.Enums;
using StudentInfoSystem.Core.Utils;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace StudentInfoSystem.UI.ViewModels;

public class StudentListViewModel
{
    private readonly IStudentService _studentService;

    public StudentListViewModel()
    {
        // 获取服务
        _studentService = Bootstrapper.AppHost.Services.GetRequiredService<IStudentService>();
    }

}