using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StudentInfoSystem.Core.Interfaces;
using StudentInfoSystem.UI.ViewModels;
using StudentInfoSystem.UI.Views.Pages;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudentInfoSystem.UI.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    // 页面实例缓存池
    private readonly Dictionary<string, UserControl> _pageCache = [];

    // 实现 INotifyPropertyChanged 接口
    public event PropertyChangedEventHandler PropertyChanged;

    // 属性变更通知方法
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }


    private UserControl _currentPage;
    public UserControl CurrentPage
    {
        get => _currentPage;
        set
        {
            if (_currentPage != value)
            {
                _currentPage = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand NavigateCommand { get; }

    public MainWindowViewModel()
    {
        NavigateCommand = new RelayCommand<string>(ExecuteNavigation);

        // 预初始化常用页面
        _pageCache["dashboard"] = new DefaultView();
    }

    private void ExecuteNavigation(string pageKey)
    {
        // 从缓存获取或创建新实例
        if (!_pageCache.TryGetValue(pageKey, out var page))
        {
            page = pageKey switch
            {
                //"dashboard" => new DashboardView(),
                //"monitor" => new MonitorView(),
                //"reports" => new ReportsView(),
                _ => new DefaultView()
            };
            _pageCache[pageKey] = page;
        }

        CurrentPage = page;

        //// 通知页面激活（可选）
        //if (page is IActivatablePage activatable)
        //    activatable.OnActivated();
    }
}