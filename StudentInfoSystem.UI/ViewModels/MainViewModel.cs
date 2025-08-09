using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.UI.Services;
using StudentInfoSystem.UI.ViewModels;
using System.Windows;

namespace StudentInfoSystem.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IStudentService _studentService;
    private readonly IQueryService _queryService;

    [ObservableProperty]
    private object? _currentViewModel;

    public MainViewModel(IStudentService studentService, IQueryService queryService)
    {
        // 这些服务实例由DI容器自动提供
        _studentService = studentService;
        _queryService = queryService;
    }



    // 添加窗口控制命令
    [RelayCommand]
    private void MinimizeWindow()
    {
        Application.Current.MainWindow.WindowState = WindowState.Minimized;
    }

    [RelayCommand]
    private void MaximizeWindow()
    {
        var window = Application.Current.MainWindow;
        window.WindowState = window.WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    [RelayCommand]
    private void CloseWindow()
    {
        Application.Current.Shutdown();
    }


}