using StudentInfoSystem.UI.Views.Pages;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

using StudentInfoSystem.UI.Views.Component;

namespace StudentInfoSystem.UI.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private Dictionary<string, UserControl> _pageCache = null!;
    private UserControl _currentPage = null!;

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainWindowViewModel()
    {
        _pageCache = []; // 明确初始化
        NavigationInit();
    }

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

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // ============================= 私有成员函数 =============================
    private void NavigationInit()
    {
        // 初始化所有页面
        _pageCache = new Dictionary<string, UserControl>
        {
            { "studentList", new StudentListView() },
            { "statistics", new StatisticsView() },
            { "settings", new SettingsView() },
        };

        ExecuteNavigation("studentList");
    }


    // ============================= 公共函数 =============================
    public void ExecuteNavigation(string pageKey)
    {
        if (!_pageCache.TryGetValue(pageKey, out var page))
        {
            // 创建页面实例，防止页面丢失
            page = pageKey switch
            {
                "studentList" => new StudentListView(),
                "statistics" => new StatisticsView(),
                "settings" => new SettingsView(),
                _ => new StudentListView() // 使用专门的错误页面
            };
            _pageCache[pageKey] = page;

            // 显示通知窗口
            ShowPageNotFoundNotification(pageKey);
        }
        CurrentPage = page;
    }

    // ============================= 私有辅助函数 =============================
    private void ShowPageNotFoundNotification(string pageKey)
    {
        // 创建自定义通知窗口
        var notification = new NotificationWindow(
            title: "页面加载问题",
            message: $"找不到请求的页面: {pageKey}\n已加载默认页面作为替代",
            icon: "Alert"
        );

        // 显示通知（非阻塞式）
        notification.Show();

        // 可选：3秒后自动关闭
        var timer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(3)
        };
        timer.Tick += (sender, e) => {
            notification.Close();
            timer.Stop();
        };
        timer.Start();
    }
}